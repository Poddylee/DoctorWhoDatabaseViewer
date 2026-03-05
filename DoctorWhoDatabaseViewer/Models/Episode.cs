using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DoctorWhoDatabaseViewer
{
    /// <summary>
    ///  Represents a Episode in the Doctor Who series.
    ///  Stores details such as title and season year.
    /// </summary>
    public class Episode
    {
        /// <summary>
        /// Gets or sets the title of the episode.
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// Gets or sets the season year of the episode.
        /// </summary>
        public int SeasonYear { get; set; }

        /// <summary>
        /// Default constructor for Episode class.
        /// </summary>
        public Episode()
        {
        }

        /// <summary>
        /// Parameterized constructor for Episode class.
        /// </summary>
        /// <param name="title">The title of the episode</param>
        /// <param name="seasonYear">The season year of the episode</param>
        public Episode(string title, int seasonYear)
        {
            Title = title;
            SeasonYear = seasonYear;
        }


    }
}
