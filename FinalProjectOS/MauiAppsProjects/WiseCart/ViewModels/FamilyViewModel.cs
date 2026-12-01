using System.Collections.Generic;

namespace WiseCart.ViewModels
{
    public class FamilyViewModel
    {
        public string Title { get; set; } = "המשפחה שלי";

        public string Description { get; set; } = "חברי רשימת הקניות המשותפת";

        public List<FamilyMember> Members { get; set; } = new List<FamilyMember>
        {
            new FamilyMember { Name = "אני", Role = "מנהל הרשימה" },
            new FamilyMember { Name = "אמא", Role = "חברת משפחה" },
            new FamilyMember { Name = "אבא", Role = "חבר משפחה" },
            new FamilyMember { Name = "אח", Role = "חבר משפחה" }
        };
    }

    public class FamilyMember
    {
        public string Name { get; set; } = "";

        public string Role { get; set; } = "";
    }
}