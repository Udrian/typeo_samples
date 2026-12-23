using TypeOEngine.Typedeaf.Core.Attributes;
using TypeOEngine.Typedeaf.Core.Entities;

namespace SpaceInvader.Data.Entities
{
    partial class SpaceData : EntityData
    {
        [TypeOProperty]
        public int NumberOfStars { get; set; } = 100;
        [TypeOProperty]
        public double Speed { get; set; } = 250;

        protected virtual void InternalInitialize() { }
    }
}
