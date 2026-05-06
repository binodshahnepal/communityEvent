using CommunityEventManagement.Models;

namespace CommunityEventManagement.Tests;

[TestClass]
public sealed class CommunityEventTests
{
    [TestMethod]
    public void HasCapacity_ReturnsTrue_WhenConfirmedRegistrationsAreBelowCapacity()
    {
        var communityEvent = new CommunityEvent("Workshop", DateTime.Today.AddDays(1), "A useful workshop for residents.", EventCategory.Workshop)
        {
            Capacity = 2
        };
        communityEvent.Registrations.Add(new Registration { Status = RegistrationStatus.Confirmed });

        Assert.IsTrue(communityEvent.HasCapacity());
    }

    [TestMethod]
    public void HasCapacity_ReturnsFalse_WhenConfirmedRegistrationsMeetCapacity()
    {
        var communityEvent = new CommunityEvent("Talk", DateTime.Today.AddDays(1), "A local history talk for residents.", EventCategory.Talk)
        {
            Capacity = 1
        };
        communityEvent.Registrations.Add(new Registration { Status = RegistrationStatus.Confirmed });

        Assert.IsFalse(communityEvent.HasCapacity());
    }

    [TestMethod]
    public void ConfirmedRegistrationCount_IgnoresCancelledRegistrations()
    {
        var communityEvent = new CommunityEvent("Cleanup", DateTime.Today.AddDays(1), "A community cleanup activity.", EventCategory.Cleanup);
        communityEvent.Registrations.Add(new Registration { Status = RegistrationStatus.Confirmed });
        communityEvent.Registrations.Add(new Registration { Status = RegistrationStatus.Cancelled });

        Assert.AreEqual(1, communityEvent.ConfirmedRegistrationCount());
    }

    [TestMethod]
    public void GetDisplayName_UsesPolymorphicOverrideForParticipant()
    {
        BaseEntity participant = new Participant
        {
            Name = "Asha Rai",
            Email = "asha.rai@example.com",
            PhoneNumber = "07123456789"
        };

        Assert.AreEqual("Asha Rai <asha.rai@example.com>", participant.GetDisplayName());
    }
}
