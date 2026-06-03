namespace TestDemo2;

public class User
{
    public string Role { get; set; }
    public string Surname { get; set; }
    public string FName{ get; set; }
    public string SName { get; set; }

    public User(string role, string surname, string fName, string sName )   
    {
        Role = role;
        Surname = surname;
        FName = fName;
        SName = sName;
    }

}
