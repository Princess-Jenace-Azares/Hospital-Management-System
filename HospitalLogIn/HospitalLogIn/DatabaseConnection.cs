using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace HospitalLogIn
{
    public class DatabaseConnection
    {
        private const string ServerName = @"JINIZ\SQLEXPRESS";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(
                "Data Source=" + ServerName +
                ";Initial Catalog=HospitalManagementDB;Integrated Security=True");
        }
    }

    public static class Db
    {
        public static DataTable GetTable(string sql, params SqlParameter[] parameters)
        {
            using (SqlConnection con = DatabaseConnection.GetConnection())
            using (SqlDataAdapter da = new SqlDataAdapter(sql, con))
            {
                if (parameters != null && parameters.Length > 0)
                    da.SelectCommand.Parameters.AddRange(parameters);

                DataTable table = new DataTable();
                da.Fill(table);
                return table;
            }
        }

        public static object GetScalar(string sql, params SqlParameter[] parameters)
        {
            using (SqlConnection con = DatabaseConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                if (parameters != null && parameters.Length > 0)
                    cmd.Parameters.AddRange(parameters);

                con.Open();
                return cmd.ExecuteScalar();
            }
        }

        public static int Execute(string sql, params SqlParameter[] parameters)
        {
            using (SqlConnection con = DatabaseConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                if (parameters != null && parameters.Length > 0)
                    cmd.Parameters.AddRange(parameters);

                con.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        public static SqlParameter P(string name, object value)
        {
            return new SqlParameter(name, value ?? DBNull.Value);
        }

        public static SqlParameter Dec(string name, object value)
        {
            SqlParameter p = new SqlParameter(name, SqlDbType.Decimal);
            p.Precision = 18;
            p.Scale = 2;
            p.Value = value ?? DBNull.Value;
            return p;
        }
    }

    public static class UiHelper
    {
        public const string Peso = "\u20B1";

        public static string Money(decimal value)
        {
            return Peso + " " + value.ToString("N2");
        }

        public static string FormatValue(object value)
        {
            if (value == null || value == DBNull.Value)
                return "";

            if (value is DateTime)
            {
                DateTime d = (DateTime)value;

                return d.TimeOfDay == TimeSpan.Zero
                    ? d.ToString("yyyy-MM-dd")
                    : d.ToString("yyyy-MM-dd HH:mm");
            }

            if (value is decimal)
                return ((decimal)value).ToString("N2");

            return Convert.ToString(value);
        }

        public static object NullIfEmpty(string text)
        {
            text = (text ?? "").Trim();

            if (text.Length == 0)
                return DBNull.Value;

            return text;
        }

        public static void Warn(string message)
        {
            MessageBox.Show(
                message,
                "Please check",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }

        public static void Info(string message, string title)
        {
            MessageBox.Show(
                message,
                title,
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        public static void ShowError(string context, Exception ex)
        {
            SqlException sql = ex as SqlException;

            string message = (sql != null && sql.Number >= 50000)
                ? sql.Message
                : context + "\n\n" + ex.Message;

            MessageBox.Show(
                message,
                "Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }

        public static void BindGrid(DataGridView grid, DataTable table)
        {
            grid.DataSource = null;
            grid.AutoGenerateColumns = true;
            grid.DataSource = table;

            grid.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            grid.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            grid.MultiSelect = false;
            grid.ReadOnly = true;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;

            foreach (DataGridViewColumn column in grid.Columns)
            {
                if (column.ValueType == typeof(decimal))
                {
                    column.DefaultCellStyle.Format = "N2";

                    column.DefaultCellStyle.Alignment =
                        DataGridViewContentAlignment.MiddleRight;
                }
            }

            grid.ClearSelection();
        }

        public static void SelectItem(ComboBox box, string value)
        {
            box.SelectedIndex = box.FindStringExact(value ?? "");
        }

        public static bool TryOptionalDecimal(
            TextBox box,
            string label,
            out object value)
        {
            value = DBNull.Value;

            string text = box.Text.Trim();

            if (text.Length == 0)
                return true;

            decimal number;

            if (!decimal.TryParse(text, out number) ||
                number <= 0 || number >= 1000)
            {
                Warn(label +
                    " must be a number greater than 0 and below 1000 (or leave it blank).");

                box.Focus();
                return false;
            }

            value = number;
            return true;
        }
    }
}