using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DoctorWhoDatabaseViewer.Models
{
    /// <summary>
    /// Represents a Companion character in the Doctor Who series.
    /// Stores details such as name, actor, associated Doctor.
    /// </summary>
    public class Companion
    {
        /// <summary>
        /// Gets or sets the ID of the Doctor associated with this companion.
        /// </summary>
        public int DoctorId { get; set; }

        /// <summary>
        /// Gets or sets the name of the companion.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the actor who played the companion.
        /// </summary>
        public string Actor { get; set; }



        /// <summary>
        /// Default constructor for Companion class.
        /// </summary>
        public Companion()
        {
        }

        /// <summary>
        /// Parameterized constructor for Companion class.
        /// </summary>
        /// <param name="name">The name of the companion</param>
        /// <param name="actor">The actor who played the companion</param>
        /// <param name="doctorId">The ID of the Doctor associated with this companion</param>
        public Companion(string name, string actor, int doctorId)
        {
            DoctorId = doctorId;
            Name = name;
            Actor = actor;
        }

    }
}
