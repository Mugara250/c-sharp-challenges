using c_sharp_challenges._05_12_2026;

namespace c_sharp_challenges_tests;

public class ContactDirectoryTests
{
    [Fact]
    public void Add_A_Contact_Twice_Fails()
    {
        var contactDirectory = new ContactDirectory();
        var added = contactDirectory.AddContact("Alice", "0781234567");
        Assert.True(added);
        Assert.Equal(1, contactDirectory.Count);

        added = contactDirectory.AddContact("alice", "0781234567");
        Assert.False(added);
        Assert.Equal(1, contactDirectory.Count);
        
        Assert.True(contactDirectory.TryGetPhoneNumber("ALICE", out var phoneNumber));
        
        Assert.False(contactDirectory.TryGetPhoneNumber("Aline", out var value));
        
        Assert.True(contactDirectory.RemoveContact("Alice"));
        Assert.Equal(0, contactDirectory.Count);
    }

    [Fact]
    public void Throws_For_Empty_Phone_Number()
    {
        var contactDirectory = new ContactDirectory();
        Assert.Throws<ArgumentException>(() => contactDirectory.AddContact("Kenny", ""));
    }
}