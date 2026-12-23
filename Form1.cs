using Assignment4._1._1;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace Assignment4._1._1
{
    public partial class Form1 : Form
    {
        Dictionary<string, Person> contacts =
            new Dictionary<string, Person>(
                StringComparer.OrdinalIgnoreCase);

        public Form1()
        {
            InitializeComponent();

            dvgContacts.ReadOnly = true;
            dvgContacts.AllowUserToAddRows = false;
            dvgContacts.AllowUserToDeleteRows = false;
            dvgContacts.MultiSelect = false;
            dvgContacts.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dvgContacts.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            btnAdd.Click += btnAdd_Click;
            btnDelete.Click += btnDelete_Click;
            btnSearch.Click += btnSearch_Click;
            btnShowAll.Click += btnShowAll_Click;
            btnClear.Click += btnClear_Click;

            DisplayContacts();
        }

        
        private void DisplayContacts()
        {
            dvgContacts.DataSource = null;
            dvgContacts.DataSource = contacts.Values.ToList();
            dvgContacts.ClearSelection();
        }

        
        private void btnAdd_Click(object sender, EventArgs e)
        {
            Person person = new Person();

            person.FirstName = txtFirstName.Text.Trim();
            person.LastName = txtLastName.Text.Trim();
            person.MobilePhone = txtMobilePhone.Text.Trim();
            person.WorkPhone = txtWorkPhone.Text.Trim();
            person.Address = txtAddress.Text.Trim();

            if (person.FirstName == "" || person.LastName == "")
            {
                MessageBox.Show("Please enter a first and last name.");
                return;
            }

            string key = person.FirstName + " " + person.LastName;

            if (contacts.ContainsKey(key))
            {
                MessageBox.Show("This contact already exists.");
                return;
            }

            contacts.Add(key, person);

            DisplayContacts();
            ClearFields();

            MessageBox.Show("Contact added successfully.");
        }

        
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dvgContacts.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a contact.");
                return;
            }

            Person person = (Person)dvgContacts
                .SelectedRows[0].DataBoundItem;

            string key = person.FirstName + " " + person.LastName;

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete " + key + "?",
                "Confirm Deletion",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                contacts.Remove(key);

                DisplayContacts();
                ClearFields();

                MessageBox.Show("Contact deleted successfully.");
            }
        }

        
        private void btnSearch_Click(object sender, EventArgs e)
        {
            string name = txtSearch.Text.Trim();

            if (name == "")
            {
                MessageBox.Show("Please enter a name.");
                return;
            }

            if (contacts.ContainsKey(name))
            {
                Person person = contacts[name];

                List<Person> searchResults = new List<Person>();

                searchResults.Add(person);

                dvgContacts.DataSource = null;
                dvgContacts.DataSource = searchResults;
                dvgContacts.ClearSelection();
            }
            else
            {
                MessageBox.Show("Contact not found.");
            }
        }

       
        private void btnShowAll_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            DisplayContacts();
        }

        
        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        
        private void ClearFields()
        {
            txtFirstName.Clear();
            txtLastName.Clear();
            txtMobilePhone.Clear();
            txtWorkPhone.Clear();
            txtAddress.Clear();
            txtSearch.Clear();
        }
    }
}
