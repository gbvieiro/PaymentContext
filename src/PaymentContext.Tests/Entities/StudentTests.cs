using System;
using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using PaymentContext.Domain.Entities;
using PaymentContext.Domain.Enums;
using PaymentContext.Domain.ValueObjects;

namespace PaymentContext.Tests.Entities;

[TestClass]
public class StudentTests
{
    private readonly Email _email;
    private readonly Document _document;
    private readonly Address _address;
    private readonly Student _student;

    public StudentTests()
    {
        var name = new Name("Bruce", "Wayne");
        _document = new Document("35111507795", EDocumentType.CPF);
        _email = new Email("batman@dc.com");
        _address = new Address("Rua 1", "1234", "Bairro Legal", "Gotham", "SP", "BR", "13400000");
        _student = new Student(name, _document, _email);            

    }

    [TestMethod]
    public void ShouldReturnErrorWhenHadActiveSubscription()
    {
        var subscription = new Subscription(null);
        var payment = new PayPalPayment("12345678", DateTime.Now, DateTime.Now.AddDays(5), 10, 10, "WAYNE CORP", _document, _address, _email);
        subscription.AddPayment(payment);
        _student.AddSubscription(subscription);
        _student.AddSubscription(subscription);

        Assert.IsTrue(_student.Invalid);
    }

    [TestMethod]
    public void ShouldReturnErrorWhenSubscriptionHasNoPayment()
    {
        var subscription = new Subscription(null);
        _student.AddSubscription(subscription);
        Assert.IsTrue(_student.Invalid);
    }

    [TestMethod]
    public void ShouldReturnSuccessWhenAddSubscription()
    {
        var subscription = new Subscription(null);
        var payment = new PayPalPayment("12345678", DateTime.Now, DateTime.Now.AddDays(5), 10, 10, "WAYNE CORP", _document, _address, _email);
        subscription.AddPayment(payment);
        _student.AddSubscription(subscription);
        Assert.IsTrue(_student.Valid);
    }

    [TestMethod]
    public void ShouldInitializePropertiesCorrectly()
    {
        var name = new Name("Bruce", "Wayne");
        var document = new Document("35111507795", EDocumentType.CPF);
        var email = new Email("batman@dc.com");
        var student = new Student(name, document, email);

        Assert.AreEqual(name, student.Name);
        Assert.AreEqual(document, student.Document);
        Assert.AreEqual(email, student.Email);
        Assert.IsNull(student.Address);
    }

    [TestMethod]
    public void ShouldReturnEmptySubscriptionsWhenCreated()
    {
        var name = new Name("Bruce", "Wayne");
        var document = new Document("35111507795", EDocumentType.CPF);
        var email = new Email("batman@dc.com");
        var student = new Student(name, document, email);

        Assert.AreEqual(0, student.Subscriptions.Count);
    }

    [TestMethod]
    public void ShouldAllowMultipleInactiveSubscriptions()
    {
        var subscription1 = new Subscription(null);
        var payment1 = new PayPalPayment("12345678", DateTime.Now, DateTime.Now.AddDays(5), 10, 10, "WAYNE CORP", _document, _address, _email);
        subscription1.AddPayment(payment1);
        subscription1.Inactivate();

        var subscription2 = new Subscription(null);
        var payment2 = new PayPalPayment("87654321", DateTime.Now, DateTime.Now.AddDays(5), 10, 10, "WAYNE CORP", _document, _address, _email);
        subscription2.AddPayment(payment2);
        subscription2.Inactivate();

        _student.AddSubscription(subscription1);
        _student.AddSubscription(subscription2);

        Assert.IsTrue(_student.Valid);
        Assert.AreEqual(2, _student.Subscriptions.Count);
    }

    [TestMethod]
    public void ShouldNotAddSubscriptionWhenInvalid()
    {
        var subscription = new Subscription(null);
        _student.AddSubscription(subscription);

        Assert.IsTrue(_student.Invalid);
        Assert.AreEqual(0, _student.Subscriptions.Count);
    }

    [TestMethod]
    public void ShouldAddSubscriptionWhenInactiveSubscriptionExists()
    {
        var inactiveSubscription = new Subscription(null);
        var payment1 = new PayPalPayment("12345678", DateTime.Now, DateTime.Now.AddDays(5), 10, 10, "WAYNE CORP", _document, _address, _email);
        inactiveSubscription.AddPayment(payment1);
        inactiveSubscription.Inactivate();
        _student.AddSubscription(inactiveSubscription);

        var activeSubscription = new Subscription(null);
        var payment2 = new PayPalPayment("87654321", DateTime.Now, DateTime.Now.AddDays(5), 10, 10, "WAYNE CORP", _document, _address, _email);
        activeSubscription.AddPayment(payment2);
        _student.AddSubscription(activeSubscription);

        Assert.IsTrue(_student.Valid);
        Assert.AreEqual(2, _student.Subscriptions.Count);
    }

    [TestMethod]
    public void ShouldReturnSubscriptionsAsReadOnlyCollection()
    {
        var subscription = new Subscription(null);
        var payment = new PayPalPayment("12345678", DateTime.Now, DateTime.Now.AddDays(5), 10, 10, "WAYNE CORP", _document, _address, _email);
        subscription.AddPayment(payment);
        _student.AddSubscription(subscription);

        var subscriptions = _student.Subscriptions;
        Assert.IsInstanceOfType(subscriptions, typeof(IReadOnlyCollection<Subscription>));
        Assert.AreEqual(1, subscriptions.Count);
    }
}
