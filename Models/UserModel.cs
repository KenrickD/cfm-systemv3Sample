public class UserSession {
    public int IdWebUser { get; set; }
    public string Name { get; set; }
    public string AccessToken { get; set; }
    public string AuthenticationType { get; set; }
    public string AppCode { get; set; }
    public DateTime TokenExpirationDate { get; set; }
    public bool IsPIC { get; set; }
    public bool IsTechnician { get; set; }
    public bool IsUser { get; set; }
}

public class UserInfoModel {
    public int idWebUser { get; set; }
    public string personName { get; set; }
    public string emailAddress { get; set; }
    public string phoneNumber { get; set; }
    public bool isPIC { get; set; }
    public bool isTechnician { get; set; }
    public bool isUser { get; set; }
    public int preferred_TimeZone_idTimeZone { get; set; }
    public int preferred_Client_idClient { get; set; }
    public string companyName { get; set; }
    public int idEmployee { get; set; }
    public string fcmToken { get; set; }
    public string cfmmcFCMToken { get; set; }
    public bool isInspectionPIC { get; set; }
}
