using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DoctorWhoDatabaseViewer.Models;

namespace DoctorWhoDatabaseViewer.Data
{
    /// <summary>
    /// Handles database access for the Doctor Who viewer application.
    /// Provides methods to retrieve Doctors, Companions, and Episodes from SQL Server.
    /// </summary>
    public class DatabaseService
    {
        private readonly string connectionString;

        public DatabaseService(string connectionString)
        {
            this.connectionString = connectionString;
        }

        /// <summary>
        /// Retrieves all Doctors from the database.
        /// Joins the DOCTOR table with EPISODE to get the debut episode information.
        /// </summary>
        /// <returns>List of Doctor objects containing basic details and picture</returns>
        /// <exception cref="Exception">Throws if database access fails</exception>

        public List<Doctor> GetDoctors()
        {
            var doctors = new List<Doctor>();

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    string doctorQuery = "SELECT DOCTORID, ACTOR, SEASONYEAR, SERIES, AGE, TITLE, PICTURE " +
                                          "FROM DOCTOR d " +
                                          "JOIN EPISODE e ON d.DEBUT = e.STORYID " +
                                          "ORDER BY DOCTORID";

                    using (SqlCommand command = new SqlCommand(doctorQuery, connection))
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Doctor doctor = new Doctor
                            {
                                DoctorId = (int) reader["DOCTORID"],
                                Actor = reader["ACTOR"] == DBNull.Value ? null : (string)reader["ACTOR"],
                                StartYear = (int)reader["SEASONYEAR"],
                                Series = reader["SERIES"] == DBNull.Value ? null : reader["SERIES"].ToString(),
                                Age = (int)reader["AGE"],
                                StartEpisodeTitle = reader["TITLE"] == DBNull.Value ? null : (string)reader["TITLE"],
                                Picture = reader["PICTURE"] == DBNull.Value ? null : (byte[])reader["PICTURE"]
                            };

                            doctors.Add(doctor);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Failed to load doctors: " + ex.Message);
            }

            return doctors;
        }

        /// <summary>
        /// Retrieves all Companions along with their associated Episodes from the database.
        /// Data is ordered by DoctorID, season year, and episode story ID.
        /// </summary>
        /// <returns>
        /// Tuple containing:
        /// - List of Companion objects
        /// - List of Episode objects corresponding to the companions
        /// </returns>
        /// <exception cref="Exception">Throws if database access fails</exception>
        public (List<Companion> companions, List<Episode> episodes) GetCompanionsAndEpisodes()
        {
            var companions = new List<Companion>();
            var episodes = new List<Episode>();

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    string companionsQuery = "SELECT d.DOCTORID, c.NAME, c.ACTOR, SEASONYEAR, TITLE " +
                                             "FROM COMPANION c " +
                                             "JOIN DOCTOR d ON c.DOCTORID = d.DOCTORID " +
                                             "JOIN EPISODE e ON c.STORYID = e.STORYID " +
                                             "ORDER BY DOCTORID, SEASONYEAR, c.STORYID";

                    using (SqlCommand command = new SqlCommand(companionsQuery, connection))
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            // Create companion object
                            companions.Add(new Companion
                            {
                                DoctorId = (int)reader["DOCTORID"],
                                Name = reader["NAME"] == DBNull.Value ? null : (string)reader["NAME"],
                                Actor = reader["ACTOR"] == DBNull.Value ? null : (string)reader["ACTOR"]
                            });

                            // Create episode object
                            episodes.Add(new Episode
                            {
                                Title = reader["TITLE"] == DBNull.Value ? null : (string)reader["TITLE"],
                                SeasonYear = (int)reader["SEASONYEAR"]
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Failed to load companions/episodes: " + ex.Message);
            }

            return (companions, episodes);
        }
    }
}
