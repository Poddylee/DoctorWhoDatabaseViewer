using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using DoctorWhoDatabaseViewer.Data;
using DoctorWhoDatabaseViewer.Models;

namespace DoctorWhoDatabaseViewer.UI
{
    /// <summary>
    /// Main form for displaying Doctor Who series data.
    /// Shows information about Doctors and their companions. 
    /// </summary>
    public partial class MainForm : Form
    {
        private readonly DatabaseService databaseService;

        private List<Doctor> doctors = new List<Doctor>();
        private List<Episode> episodes = new List<Episode>();
        private List<Companion> companions = new List<Companion>();

        /// <summary>
        /// Initializes the form, sets up event handlers, and loads data from the database.
        /// </summary>
        public MainForm()
        {
            InitializeComponent();
            databaseService = new DatabaseService(@"Data Source=.\SQLEXPRESS;Initial Catalog=COMP10204_Lab5;Integrated Security=True");

            LoadDoctorsAndCompanions();
            DoctorComboBox.SelectedIndexChanged += DoctorComboBox_SelectedIndexChanged;
        }

        /// <summary>
        /// Loads Doctor, Companion, and Episode data from the database.
        /// Populates the DoctorComboBox and local lists.
        /// Handles connection errors and updates the status label.
        /// </summary>
        private void LoadDoctorsAndCompanions()
        {
            DoctorComboBox.Items.Clear();
            doctors = new List<Doctor>();
            companions = new List<Companion>();
            episodes = new List<Episode>();

            try
            {
                // Retrieve data from database
                doctors = databaseService.GetDoctors();
                (companions, episodes) = databaseService.GetCompanionsAndEpisodes();

                // Populate the ComboBox with Doctor IDs
                foreach (var doctor in doctors)
                {
                    DoctorComboBox.Items.Add(doctor.DoctorId);
                }
                StatusLabel.ForeColor = Color.Green;
                StatusLabel.Text = "Database load successful";
            }
            catch (Exception ex)
            {
                StatusLabel.ForeColor = Color.Red;
                StatusLabel.Text = "Database Connection failed - check Connection String : " + ex.Message;
            }

        }

        /// <summary>
        /// Updates the UI when a Doctor is selected from the ComboBox.
        /// Shows Doctor details, picture, and their companions with corresponding episodes.
        /// </summary>
        /// <param name="sender">The control that triggered the event</param>
        /// <param name="e">Event data</param>
        private void DoctorComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (DoctorComboBox.SelectedIndex == -1) return;

            int selectedDoctorId = (int)DoctorComboBox.SelectedItem;
            Doctor doctor = doctors.Find(d => d.DoctorId == selectedDoctorId);

            if (doctor == null) return;

            // Update Doctor details
            ActorLabel.Text = doctor.Actor;
            YearLabel.Text = doctor.StartYear.ToString();
            SeriesLabel.Text = doctor.Series;
            AgeLabel.Text = doctor.Age.ToString();
            EpisodeLabel.Text = doctor.StartEpisodeTitle;

            DoctorPictureBox.Image = doctor.Picture != null && doctor.Picture.Length > 0
                ? Image.FromStream(new MemoryStream(doctor.Picture))
                : null;

            // Populate companions list
            CompanionsListBox.Items.Clear();

            for (int i = 0; i < companions.Count; i++)
            {
                if (companions[i].DoctorId == doctor.DoctorId)
                {
                    // Warning: current code assumes companions[i] corresponds to episodes[i]
                    CompanionsListBox.Items.Add($"{companions[i].Name} ({companions[i].Actor})");
                    CompanionsListBox.Items.Add($"{episodes[i].Title} ({episodes[i].SeasonYear})");
                    CompanionsListBox.Items.Add("  ");
                }
            }
        }

        /// <summary>
        /// Handles the Exit menu item click event to close the application.
        /// </summary>
        /// <param name="sender">The control that triggered the event</param>
        /// <param name="e">Event data</param>
        private void ExitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
