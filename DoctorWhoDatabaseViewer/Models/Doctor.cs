using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DoctorWhoDatabaseViewer.Models
{
    /// <summary>
    /// Represents a Doctor in the Doctor Who series.
    /// Stores details such as actor, start year, series, age, debut episode, and picture.
    /// </summary>
    public class Doctor
    {
        /// <summary>
        /// Gets or sets the ID of the Doctor.
        /// </summary>
        public int DoctorId { get; set; }

        /// <summary>
        /// Gets or sets the actor who played the Doctor.
        /// </summary>
        public string Actor { get; set; }

        /// <summary>
        /// Gets or sets the start year of the Doctor's tenure.
        /// </summary>
        public int StartYear { get; set; }

        /// <summary>
        /// Gets or sets the series in which the Doctor appeared.
        /// </summary>
        public string Series { get; set; }

        /// <summary>
        /// Gets or sets the age of the actor at the start of the Doctor.
        /// </summary>
        public int Age { get; set; }

        /// <summary>
        /// Gets or sets the title of the Doctor's debut episode.
        /// </summary>
        public string StartEpisodeTitle { get; set; }

        /// <summary>
        /// Gets or sets the picture of the Doctor as a byte array.
        /// </summary>
        public byte[] Picture { get; set; }

        /// <summary>
        /// Default constructor for Doctor class.
        /// </summary>
        public Doctor()
        {
        }

        /// <summary>
        /// Parameterized constructor for Doctor class.
        /// </summary>
        /// <param name="doctorId">Unique ID of the Doctor</param>
        /// <param name="actor">The actor who played the Doctor</param>
        /// <param name="startYear">The start year of the Doctor's tenure</param>
        /// <param name="series">The series in which the Doctor appeared</param>
        /// <param name="age">The age of the actor at the start of the Doctor</param>
        /// <param name="title">The title of the Doctor's debut episode</param>
        /// <param name="picture">The picture of the Doctor as a byte array</param>
        public Doctor(int doctorId, string actor, int startYear, string series, int age, string title, byte[] picture)
        {
            DoctorId = doctorId;
            Actor = actor;
            StartYear = startYear;
            Series = series;
            Age = age;
            StartEpisodeTitle = title;
            Picture = picture;
        }
    }
}
