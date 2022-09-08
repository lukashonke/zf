using System.Collections;
using System.Collections.Generic;
using System.Linq;
using _ProjectGama.Scripts.Common;
using _ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities.Traps;
using Assets._ProjectGama.Scripts.Scriptable;

namespace Assets._ProjectGama.Scripts.Data.Ai.Orchestrator
{
    public class AiOrchestrator
    {
        private readonly Gamesystem system;

        public AiOrchestrator(Gamesystem system)
        {
            this.system = system;
        }

        public void Start()
        {
            if (PerformanceSettings.throttleAi)
            {
                system.StartCoroutine(MonsterCoroutine(Queues.MonsterAiLowPriority));
                system.StartCoroutine(MonsterCoroutine(Queues.MonsterAiHighPriority));
                system.StartCoroutine(MonsterCoroutine(Queues.MonsterAiMediumPriority));
                system.StartCoroutine(PlayerCoroutine(Queues.HighPriorityAi));
                system.StartCoroutine(TrapCoroutine(Queues.Traps));
            }
        }
        
        private IEnumerator TrapCoroutine(Queues queue)
        {
            var settings = system.performanceSettings.queueSettings.FirstOrDefault(q => q.queue == queue);

            List<Trap> buffer = new List<Trap>();

            var gameobjects = GameobjectHolder.Instance;

            while (true)
            {
                yield return null;
                
                buffer.AddRange(gameobjects.traps);
                
                var remainingJobs = settings.jobsPerFrame;

                for (var index = 0; index < buffer.Count; index++)
                {
                    Trap trap = buffer[index];
                    if (trap == null) continue;

                    if (trap.DoAITick())
                    {
                        remainingJobs--;
                    }

                    if (remainingJobs <= 0)
                    {
                        remainingJobs = settings.jobsPerFrame;
                        yield return null;
                    }
                }

                buffer.Clear();
            }
        }
        
        private IEnumerator PlayerCoroutine(Queues queue)
        {
            var settings = system.performanceSettings.queueSettings.FirstOrDefault(q => q.queue == queue);

            List<Player> buffer = new List<Player>();

            var gameobjects = GameobjectHolder.Instance;

            while (true)
            {
                yield return null;
                
                buffer.AddRange(gameobjects.players);
                
                var remainingJobs = settings.jobsPerFrame;

                for (var index = 0; index < buffer.Count; index++)
                {
                    Player player = buffer[index];
                    if (player == null) continue;

                    if (player.DoAITick())
                    {
                        remainingJobs--;
                    }

                    if (remainingJobs <= 0)
                    {
                        remainingJobs = settings.jobsPerFrame;
                        yield return null;
                    }
                }

                buffer.Clear();
            }
        }

        private IEnumerator MonsterCoroutine(Queues queue)
        {
            var settings = system.performanceSettings.queueSettings.FirstOrDefault(q => q.queue == queue);

            List<Zombie> buffer = new List<Zombie>();

            var gameobjects = GameobjectHolder.Instance;

            while (true)
            {
                yield return null;
                
                buffer.AddRange(gameobjects.zombies.Where(z => z.GetAiQueue() == queue));
                
                var remainingJobs = settings.jobsPerFrame;

                for (var index = 0; index < buffer.Count; index++)
                {
                    Zombie zombie = buffer[index];
                    if (zombie == null) continue;

                    if (zombie.DoAITick())
                    {
                        remainingJobs--;
                    }

                    if (remainingJobs <= 0)
                    {
                        remainingJobs = settings.jobsPerFrame;
                        yield return null;
                    }
                }

                buffer.Clear();
            }
        }
    }
}