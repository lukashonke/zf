using System;
using System.Collections.Generic;

namespace InsaneScatterbrain.Threading
{
    /// <summary>
    /// Basic handler of main thread commands. It queues the commands and executes any commands in the queue on update.
    /// </summary>
    public class MainThreadCommandHandler : IMainThreadCommandHandler
    {
        private readonly Queue<IMainThreadCommand> queue = new Queue<IMainThreadCommand>();

        /// <inheritdoc cref="IMainThreadCommandHandler.Queue"/>
        public void Queue(Action action, bool waitForCompletion = true)
        {
            var command = new MainThreadCommand(action);
            lock (queue)
            {
                queue.Enqueue(command);
            }

            if (!waitForCompletion) return;
            
            command.WaitForCompletion();
        }

        /// <inheritdoc cref="IMainThreadCommandHandler.Update"/>
        public void Update()
        {
            lock (queue)
            {
                if (queue.Count == 0) return;
                
                while (queue.Count > 0)
                {
                    var command = queue.Dequeue();
                    command.Execute(); 
                    if (!command.Done) queue.Enqueue(command);
                }
            }
        }
    }
}
