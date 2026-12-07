namespace Arquimedes.Physics
{
    public abstract class PhysicsBase
    {
        // I think it's in kilograms
        public double Weight { get; set; }

        public double Mass => Weight / PhysicsConstants.PlanetGravity;

        /// <summary>
        /// The size is defined as cm³
        /// </summary>
        public virtual int Volume { get; set; }

        /// <summary>
        /// The height in cm
        /// </summary>
        public int Height { get; set; }

        /// <summary>
        /// The length in cm
        /// </summary>
        public int Length { get; set; }

        /// <summary>
        /// The broadness in cm
        /// </summary>
        public int Broadness { get; set; }

    }
}

