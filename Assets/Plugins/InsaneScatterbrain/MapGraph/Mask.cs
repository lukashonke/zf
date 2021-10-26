using System.Collections.Generic;

namespace InsaneScatterbrain.MapGraph
{
    /// <summary>
    /// Represents a collection of points that are masked. Usually used to determine whether something is allowed to
    /// be placed on a certain position or not.
    /// </summary>
    public class Mask
    {
        private readonly HashSet<int> unmaskedPoints;
        
        /// <summary>
        /// Gets all the unmasked points.
        /// </summary>
        public IReadOnlyCollection<int> UnmaskedPoints => unmaskedPoints;
        
        public Mask()
        {
            unmaskedPoints = new HashSet<int>();
        }

        private Mask(IEnumerable<int> existingUnmaskedPoints)
        {
            unmaskedPoints = new HashSet<int>(existingUnmaskedPoints);
        }

        /// <summary>
        /// Marks a point as unmasked.
        /// </summary>
        /// <param name="point">The point.</param>
        public void UnmaskPoint(int point)
        {
            unmaskedPoints.Add(point);
        }

        /// <summary>
        /// Marks a point as masked.
        /// </summary>
        /// <param name="point">The point.</param>
        public void MaskPoint(int point)
        {
            unmaskedPoints.Remove(point);
        }

        /// <summary>
        /// Creates a clone of this mask.
        /// </summary>
        /// <returns>The cloned mask instance.</returns>
        public Mask Clone()
        {
            return new Mask(unmaskedPoints);
        }

        /// <summary>
        /// Merges this mask and the other mask together to create a new mask instance.
        /// </summary>
        /// <param name="otherMask">The other mask.</param>
        /// <returns>The new merged mask instance.</returns>
        public Mask Merge(Mask otherMask)
        {
            var totalUnmaskedPoints = new HashSet<int>(UnmaskedPoints);
            totalUnmaskedPoints.IntersectWith(otherMask.UnmaskedPoints);
            
            return new Mask(totalUnmaskedPoints);
        }

        /// <summary>
        /// Checks whether the given point is masked or not according to this mask.
        /// </summary>
        /// <param name="point">The point.</param>
        /// <returns>True if the point is masked, false otherwise.</returns>
        public bool IsPointMasked(int point)
        {
            return !unmaskedPoints.Contains(point);
        }
    }
}