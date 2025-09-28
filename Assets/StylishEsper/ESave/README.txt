Documentation is available online.

https://stylishesper.gitbook.io/esave/esave-pro


Saving
------
1. Loading the Save State
The first step to saving data is loading the save state. You will need a save state ID. See Save States for more information.

SaveState saveState = null;
ESave.Load(mySaveStateID).OnComplete(result =>
{
    saveState = result;
});
This method returns a Save Operation (result type: SaveState).

2. Saving Data
Each piece of data in a save state has an ID (string). This makes it possible to retrieve specific data by ID.

Saving data can be done with a single line with  the AddData method. 

saveState.AddData("MyDataID", data);

The first parameter is the ID of the data, and the second parameter is the data itself. Any serializable data type can be saved. However,  most Unity types are not savable. ESave can save common Unity data types, including (but not limited to) Vector2, Vector3, Quaternion, Color, Transform, and RectTransform.

This method returns a Save Operation (result type: bool).

3. Save Confirmation
The ESave.Save method finalizes all changes made to a save state. It should not be called after every AddData operation. Instead, it should only be used when the game needs to save progress to a specific save state—typically when the player manually saves through the save menu by overwriting an existing save or creating a new one.

In other words, this method should be used minimally and only when necessary. See Save States for more information.

ESave.Save(saveState);

This method returns a Save Operation (result type: SaveState).

Loading
-------
1. Getting the Save State
The first step to saving data is loading the save state. You will need a save state ID. See Save States for more information. 

SaveState saveState = ESave.GetSaveState(mySaveStateID);

2. Loading Data
Each ESave method that loads data only accepts one parameter, which is the ID of the data. 

Getting Data
The main method to load data is saveState.GetData. This method accepts any type as a parameter.

// Where T is the data type
saveState.GetData<T>("DataID").OnComplete(result =>
{
    Debug.Log(result);
});
This method returns a Save Operation (result type: T).

You can also retrieve a list of data of the same type:

// Where T is the data type
saveState.GetData<T>("DataID", "DataID2", "DataID3").OnComplete(result =>
{
    Debug.Log(result.Count);
});
This method returns a Save Operation (result type: List<T>).

Special Methods
ESave features special methods to retrieve data for some Unity types.

Vector2
saveState.GetVector2("DataID").OnComplete(v2 => Debug.Log(v2));

Vector3
saveState.GetVector3("DataID").OnComplete(v3 => Debug.Log(v3));

Quaternion
saveState.GetQuaternion("DataID").OnComplete(q => Debug.Log(q));

Color
saveState.GetColor("DataID").OnComplete(c => Debug.Log(c));

Transform
// Returns a SavableTransform
saveState.GetTransform("DataID").OnComplete(st =>
{
    // Set position and rotation
    transform.SetPositionAndRotation(st.Position, st.Rotation);
});

RectTransform
saveState.GetRectTransform("DataID").OnComplete(srt =>
{
    // Set anchored position, size, and rotation
    var rectTransform = transform as RectTransform;
    rectTransform.anchoredPosition = srt.AnchoredPosition;
    rectTransform.sizeDelta = srt.SizeDelta;
    rectTransform.rotation = srt.Rotation;
});