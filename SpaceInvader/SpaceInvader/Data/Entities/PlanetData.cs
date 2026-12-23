using TypeOEngine.Typedeaf.Core.Attributes;
using TypeOEngine.Typedeaf.Core.Entities;

namespace SpaceInvader.Data.Entities
{
    partial class PlanetData : EntityData, IMovementData
    {
        [TypeOProperty]
        public double Speed { get; set; } = 50;

        protected virtual void InternalInitialize() { }
    }
}
