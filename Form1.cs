using System;
using System.Data;
using System.Windows.Forms;

namespace To_Do_List
{
    public partial class todoList : Form
    {
        public todoList()
        {
            InitializeComponent();
        }

        DataTable toDos = new DataTable();
        bool isEditing = false;

        private void ToDoList_Load(object sender, EventArgs e)
        {
            // Create columns
            toDos.Columns.Add("Title");
            toDos.Columns.Add("Description");

            // Point our DataGridView to our DataSource
            toDoListGrid.DataSource = toDos;
        }

    }
}
