using System;

namespace SmartDelivery
{
    #region Part 01 - Theoretical Questions

    /*
     * Q1-a) Overloading vs Overriding
     *   - Overloading: several methods with the SAME name but DIFFERENT parameters
     *     (number / type / order) in the same class (or inherited). Resolved at compile time.
     *   - Overriding: a derived class gives a NEW implementation to a virtual/abstract method
     *     of the base class with the SAME signature (using 'override'). Resolved at runtime.
     *
     * Q1-b) Static vs Dynamic Binding
     *   - Static (early) binding: the method to call is decided at COMPILE time
     *     (overloaded methods, non-virtual methods, static methods).
     *   - Dynamic (late) binding: the method to call is decided at RUN time based on the
     *     real type of the object, not the reference type (virtual methods + override).
     *
     * Q2-a) Purpose of 'sealed' on a class
     *   It prevents any other class from inheriting from it. Used to protect the design,
     *   stop unwanted extension, and sometimes for small performance gains.
     *
     * Q2-b) Sealed class vs Sealed method
     *   - Sealed class: the whole class cannot be inherited at all.
     *   - Sealed method: the class can still be inherited, but this specific overridden
     *     method cannot be overridden again in further derived classes.
     *
     * Q2-c) Can a sealed method be overridden?
     *   No. 'sealed' stops the override chain at that point, so classes that inherit
     *   later cannot change that behavior. It can only be applied together with 'override'.
     */

    #endregion
}
