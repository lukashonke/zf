using System.Collections;
using System.Collections.Generic;
using Unity.Collections;
using UnityEngine.Jobs;

namespace Assets._ProjectGama.Scripts.Mono.Movement.ZP
{
    public class StatusbarJob
    {
        public void Start(GameobjectHolder holder, List<Statusbar> statusBars)
        {
            holder.StartCoroutine(UpdateCoroutine(statusBars));
        }

        public void LateUpdate(List<Statusbar> statusBars)
        {
            foreach (var statusbar in statusBars)
            {
                statusbar.DoLateUpdate();
            }
        }

        private IEnumerator UpdateCoroutine(List<Statusbar> statusBars)
        {
            List<Statusbar> buffer = new List<Statusbar>();
            
            while (true)
            {
                int limit = Gamesystem.Instance.performanceSettings.statusbarUpdatePerFrame;

                buffer.AddRange(statusBars);
                
                foreach (var statusbar in buffer)
                {
                    if (statusbar != null)
                    {
                        if (statusbar.RecalculateIfNeeded())
                        {
                            limit--;
                        }
                    }

                    if (limit <= 0)
                    {
                        yield return null;
                    }
                }
                
                buffer.Clear();
                yield return null;
            }
        }

        //TODO implement?
        public struct StatusbarMoveJobs : IJobParallelForTransform
        {
            public void Execute(int index, TransformAccess transform)
            {
                throw new System.NotImplementedException();
            }
        }

        public struct StatusbarUpdateJobs : IJobParallelForTransform
        {
            public void Execute(int index, TransformAccess transform)
            {
            }
        }
    }
}