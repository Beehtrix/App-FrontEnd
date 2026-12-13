namespace App_FrontEnd.Models;

public class CountResp
{
    public int count { get; set; }
}

public class PersonItem
{
    public string personRowKey { get; set; }
    public string firstName { get; set; }
    public string surname { get; set; }
    public string nationality { get; set; }
    public string flagCode { get; set; }
    public int eventCount { get; set; }
}

public class PeopleResp
{
    public List<PersonItem> items { get; set; }
}
