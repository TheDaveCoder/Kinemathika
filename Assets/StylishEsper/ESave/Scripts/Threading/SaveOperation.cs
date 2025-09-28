//***************************************************************************************
// Writer: Stylish Esper
//***************************************************************************************

using Esper.ESave.Settings;
using System;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine.Events;

namespace Esper.ESave.Threading
{
    /// <summary>
    /// Save state background operation.
    /// </summary>
    /// <typeparam name="T">The result type.</typeparam>
    public class SaveOperation<T>
    {
        /// <summary>
        /// The current state of the operation.
        /// </summary>
        public State state { get; protected set; }

        /// <summary>
        /// The thread used by the operation.
        /// </summary>
        protected Thread thread;

        /// <summary>
        /// The action to execute in the thread.
        /// </summary>
        protected Func<T> action;

        /// <summary>
        /// The multithread mode.
        /// </summary>
        protected ESaveSettings.MultithreadMode multithreadMode;

        /// <summary>
        /// The result.
        /// </summary>
        public T Result { get; protected set; }

        /// <summary>
        /// The task.
        /// </summary>
        public Task<T> task;

        /// <summary>
        /// A callback for when the operation has completed, canceled, or failed. Events are cleared
        /// after the operation has ended.
        /// </summary>
        public UnityEvent onEnded = new();

        /// <summary>
        /// A callback for when the operation has completed. Events are cleared after the operation has ended.
        /// </summary>
        public UnityEvent onCompleted = new();

        /// <summary>
        /// A callback for when the operation has failed. Events are cleared after the operation has ended.
        /// </summary>
        public UnityEvent onFailed = new();

        /// <summary>
        /// The main thread context.
        /// </summary>
        protected static SynchronizationContext mainThreadContext;

        /// <summary>
        /// Constructor.
        /// </summary>
        public SaveOperation()
        {

        }

        /// <summary>
        /// Constructor. This will immediately start the operation.
        /// </summary>
        /// <param name="action">The action to execute.</param>
        /// <param name="multithreadMode">The multithread mode.</param>
        public SaveOperation(Func<T> action, ESaveSettings.MultithreadMode multithreadMode)
        {
            this.action = action;
            this.multithreadMode = multithreadMode;
            task = Start();
        }

        /// <summary>
        /// Binds this operation with another.
        /// </summary>
        /// <typeparam name="T2">The type.</typeparam>
        /// <param name="operation">The operation to bind with.</param>
        public void BindStart<T2>(SaveOperation<T2> operation, Func<T2, T> converter)
        {
            Result = default;
            ESave.onSaveOperationStarted?.Invoke();

            operation.OnEnd(x =>
            {
                Result = converter(x);
                state = (State)operation.state;
                OnOperationEnded();         
            });
        }

        /// <summary>
        /// Starts the operation.
        /// </summary>
        public async Task<T> Start()
        {
            Result = default;
            ESave.onSaveOperationStarted?.Invoke();

            Action operation = () =>
            {
                state = State.Ongoing;

                try
                {
                    Result = action();
                    state = State.Completed;
                }
                catch (Exception ex)
                {
                    ESaveLogger.LogWarning($"Save State: operation failed. Error: {ex}");
                    state = State.Failed;
                }
            };

            if (mainThreadContext == null)
            {
                mainThreadContext = SynchronizationContext.Current;
            }

            if (ESave.Settings.multithreadMode == ESaveSettings.MultithreadMode.Disabled || multithreadMode == ESaveSettings.MultithreadMode.Disabled)
            {
                operation();
                OnOperationEnded();
            }
            else
            {
                await Task.Run(() =>
                {
                    operation();
                    mainThreadContext.Post(_ => OnOperationEnded(), null);
                });
            }

            return Result;
        }

        /// <summary>
        /// Cancels the operation.
        /// </summary>
        public void Cancel()
        {
            if (thread != null && thread.IsAlive)
            {
                thread.Abort();
                state = State.Canceled;
                OnOperationEnded();
            }
        }

        /// <summary>
        /// Adds an event that executes when the operation has ended.
        /// </summary>
        /// <param name="action">The on end action.</param>
        public SaveOperation<T> OnEnd(Action<T> action)
        {
            onEnded.AddListener(() => action.Invoke(Result));

            if (state != State.NotStarted && state != State.Ongoing)
            {
                onEnded.Invoke();
                onEnded.RemoveAllListeners();
            }

            return this;
        }

        /// <summary>
        /// Adds an event that executes if the operation is successfully completed.
        /// </summary>
        /// <param name="action">The on complete action.</param>
        public SaveOperation<T> OnComplete(Action<T> action)
        {
            onCompleted.AddListener(() => action.Invoke(Result));

            if (state == State.Completed)
            {
                onCompleted.Invoke();
                onCompleted.RemoveAllListeners();
            }

            return this;
        }

        /// <summary>
        /// Adds an event that executes if the operation failed.
        /// </summary>
        /// <param name="action">The on fail action.</param>
        public SaveOperation<T> OnFail(Action action)
        {
            onFailed.AddListener(() => action.Invoke());

            if (state == State.Failed)
            {
                onFailed.Invoke();
                onFailed.RemoveAllListeners();
            }

            return this;
        }

        /// <summary>
        /// Executes operation ended events.
        /// </summary>
        private void OnOperationEnded()
        {
            onEnded.Invoke();

            if (state == State.Completed)
            {
                onCompleted.Invoke();
            }
            else if (state == State.Failed)
            {
                onFailed.Invoke();
            }

            onEnded.RemoveAllListeners();
            onCompleted.RemoveAllListeners();
            onFailed.RemoveAllListeners();

            ESave.onSaveOperationEnded?.Invoke();
        }

        /// <summary>
        /// The state of an operation.
        /// </summary>
        public enum State
        {
            /// <summary>
            /// Operation has not begun.
            /// </summary>
            NotStarted,

            /// <summary>
            /// Operation is ongoing.
            /// </summary>
            Ongoing,

            /// <summary>
            /// The operation completed.
            /// </summary>
            Completed,

            /// <summary>
            /// The operation was canceled.
            /// </summary>
            Canceled,

            /// <summary>
            /// The operation failed.
            /// </summary>
            Failed
        }
    }
}