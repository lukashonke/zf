using System;
using System.Collections.Generic;

namespace InsaneScatterbrain.Services
{
    /// <summary>
    /// Class to keep track of objects that should all be disposed at some point, when Dispose is called.
    /// </summary>
    public class Disposer
    {
        private readonly Stack<IDisposable> disposables = new Stack<IDisposable>();

        /// <summary>
        /// Adds the object for disposing.
        /// </summary>
        /// <param name="disposable">The disposable object.</param>
        public void Add(IDisposable disposable)
        {
            disposables.Push(disposable);
        }
        
        /// <summary>
        /// Disposes all added disposable objects.
        /// </summary>
        public void Dispose()
        {
            while (disposables.Count > 0)
            {
                disposables.Pop().Dispose();
            }
        }
    }
}