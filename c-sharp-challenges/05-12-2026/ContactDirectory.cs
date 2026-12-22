namespace c_sharp_challenges._05_12_2026;

using System.Collections.Generic;

public class ContactDirectory
{
    private readonly Dictionary<string, string> _contacts =
        new Dictionary<string, string>(
            System.StringComparer.OrdinalIgnoreCase
        );

    public bool AddContact(string name, string phoneNumber)
    {
        // TODO
        if (string.IsNullOrEmpty(name) || string.IsNullOrWhiteSpace(name)) throw new ArgumentException();
        if (string.IsNullOrEmpty(phoneNumber) || string.IsNullOrWhiteSpace(phoneNumber)) throw new ArgumentException();
        if (_contacts.ContainsKey(name)) return false;
        _contacts.Add(name, phoneNumber);
        return true;
    }

    public bool TryGetPhoneNumber(string name, out string phoneNumber)
    {
        // TODO
        var exists = _contacts.TryGetValue(name, out string value);
        if (exists)
        {
            phoneNumber = value;
            return true;
        }
        phoneNumber = string.Empty;
        return false;
    }

    public bool RemoveContact(string name)
    {
        return _contacts.Remove(name);
    }

    public int Count => _contacts.Count;
}

/*1. `AddContact` must add a contact and return `true`. If the name already exists, it must return `false` without replacing the existing phone number.
2. Contact names must be matched case-insensitively. For example, `"Alice"` and `"alice"` refer to the same contact.
3. `TryGetPhoneNumber` must return `true` and provide the phone number when the contact exists. Otherwise, return `false` and assign `string.Empty` to the output parameter.
4. `RemoveContact` must return `true` when a contact is successfully removed, or `false` when it does not exist.
5. A null, empty, or whitespace-only name must be rejected by all three operations with `ArgumentException`. 
Phone numbers must not be null, empty, or whitespace-only when adding a contact; otherwise, throw `ArgumentException`.*/