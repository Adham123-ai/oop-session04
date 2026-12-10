namespace SmartDelivery
{
    #region Assignment 04 - Part 01 - Theoretical Questions

    /*
     * Q1-a) What is Abstraction?
     *   Abstraction means exposing only WHAT an object does (its essential features) and hiding
     *   HOW it does it (the implementation details). In C# it is done with abstract classes and interfaces.
     *
     * Q1-b) Why is it one of the four pillars of OOP?
     *   Because it reduces complexity, lets code depend on contracts instead of concrete classes
     *   (loose coupling), makes it easy to add new types (new shipment types) without changing existing
     *   code, and enables polymorphism. The four pillars are: Encapsulation, Inheritance,
     *   Polymorphism, Abstraction.
     *
     * Q2-a) Abstract Class vs Interface
     *   - Abstract class: can have fields, constructors, implemented members AND abstract members,
     *     access modifiers; a class can inherit from only ONE. Represents an "is-a" relationship
     *     with shared state/code.
     *   - Interface: a contract (members without implementation, no fields or constructors);
     *     a class can implement MANY. Represents a "can-do" capability.
     *
     * Q2-b) When to choose an Interface?
     *   When unrelated classes must share a capability (e.g. ITrackable, IInsurable), when a class needs
     *   several contracts at once, when there is no shared state or code, or when you want loose coupling
     *   and easy testing.
     *
     * Q2-c) Multiple inheritance?
     *   - A class CANNOT inherit from multiple abstract classes (C# has no multiple class inheritance).
     *   - A class CAN implement multiple interfaces.
     */

    #endregion
}
