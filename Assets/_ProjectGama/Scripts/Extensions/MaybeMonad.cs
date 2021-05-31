using System;

/* *****************************************************************************
 * File:    MaybeMonad.cs
 * Author:  Philip Pierce - Thursday, September 18, 2014
 * Description:
 *  Allows checking of null values on monads or nested chains of properties/functions
 *  
 * History:
 *  Thursday, September 18, 2014 - Created
 * ****************************************************************************/

/// <summary>
/// Allows checking of null values on monads or nested chains of properties/functions
/// </summary>
public static class MaybeMonad
{
    /// <summary>
    /// This method will return the ‘current’ value just like Where() does, but in 
    /// case null was passed, it will return a different value that we supply.
    /// </summary>
    /// <typeparam name="TInput">input data type</typeparam>
    /// <typeparam name="TResult">output data type</typeparam>
    /// <param name="o">the object to check</param>
    /// <param name="evaluator">evaluation function</param>
    /// <param name="failureValue">value to return if object is null</param>
    /// <example>
    /// string postCode = this.With(x => person).With(x => x.Address)
    ///           .Return(x => x.PostCode, string.Empty);
    /// </example>
    public static TResult Return<TInput, TResult>(this TInput o, Func<TInput, TResult> evaluator, TResult failureValue)
        where TInput : class
    {
        return (o == null) ?
            failureValue :
            evaluator(o);
    }

    /// <summary>
    /// This method will return the ‘current’ value just like Where() does, but in 
    /// case null was passed, it will return a different value that we supply.
    /// </summary>
    /// <typeparam name="TInput">input data type</typeparam>
    /// <typeparam name="TResult">output data type</typeparam>
    /// <param name="o">the object to check</param>
    /// <param name="evaluator">evaluation function</param>
    /// <param name="failureValue">value to return if object is null</param>
    /// <example>
    /// string postCode = this.With(x => person).With(x => x.Address)
    ///           .Return(x => x.PostCode, string.Empty);
    /// </example>
    public static TResult Return<TInput, TResult>(this TInput o, Func<TInput, TResult> evaluator, Func<TInput, TResult> failureValue)
        where TInput : class
    {
        return (o == null) ?
            failureValue(o) :
            evaluator(o);
    }
}