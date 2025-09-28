public class AuthResult
{
    public bool Success { get; }
    public string Message { get; }
    public LoginResponse Data { get; }

    private AuthResult(bool success, string message, LoginResponse data = null)
    {
        Success = success;
        Message = message;
        Data = data;
    }

    public static AuthResult Ok(LoginResponse data) =>
        new AuthResult(true, "Success", data);

    public static AuthResult Fail(string message) =>
        new AuthResult(false, message);
}
