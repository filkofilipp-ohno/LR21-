using System;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;
using Word = Microsoft.Office.Interop.Word;

namespace Lab28
{
    public partial class MainWindow : Window
    {
        private SqlConnection conn;
        private DataTable dtMaster;
        private DataTable dtDevice;
        private DataTable dtRepair;
        private DataRowView pendingUpdate;

        public MainWindow()
        {
            InitializeComponent();

            conn = new SqlConnection(
                @"Data Source=REDISSKA87CM;
                Initial Catalog=РемонтПриборовБД;
                Integrated Security=True;
                TrustServerCertificate=True;
                Encrypt=False;");
            conn.Open();

            LoadMaster();
            LoadDevice();
            LoadRepair();

            dgMaster.CellEditEnding += dgMaster_CellEditEnding;
            dgDevice.CellEditEnding += dgDevice_CellEditEnding;
            dgRepair.CellEditEnding += dgRepair_CellEditEnding;

            dgMaster.CurrentCellChanged += dgMaster_CurrentCellChanged;
            dgDevice.CurrentCellChanged += dgDevice_CurrentCellChanged;
            dgRepair.CurrentCellChanged += dgRepair_CurrentCellChanged;

            dgRepair.AutoGeneratingColumn += (s, e) =>
            {
                if (e.PropertyName == "Имя мастера" ||
                    e.PropertyName == "Название прибора")
                    e.Column.IsReadOnly = true;
            };
        }

        private void ExportReport_Click(object sender, RoutedEventArgs e)
        {
            Word.Application app = null;
            Word.Document doc = null;

            try
            {
                SaveFileDialog dlg = new SaveFileDialog();
                dlg.Filter = "Word Document (*.docx)|*.docx";
                dlg.FileName = "Отчёт по ремонтам.docx";
                if (dlg.ShowDialog() != true) return;

                app = new Word.Application();
                doc = app.Documents.Add();

                DataTable tables = ExecuteSelectToTable(
                    "SELECT TABLE_NAME FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_TYPE='BASE TABLE'");

                foreach (DataRow tr in tables.Rows)
                {
                    string tbl = tr["TABLE_NAME"].ToString();
                    DataTable dt = ExecuteSelectToTable($"SELECT * FROM [{tbl}]");

                    Word.Range rng = doc.Content;
                    rng.Collapse(Word.WdCollapseDirection.wdCollapseEnd);
                    rng.InsertParagraphAfter();
                    rng = doc.Content;
                    rng.Collapse(Word.WdCollapseDirection.wdCollapseEnd);
                    rng.InsertAfter(tbl + "\n");
                    rng.Collapse(Word.WdCollapseDirection.wdCollapseEnd);

                    if (dt.Columns.Count == 0) continue;

                    Word.Table wt = doc.Tables.Add(rng, dt.Rows.Count + 1, dt.Columns.Count);

                    for (int c = 0; c < dt.Columns.Count; c++)
                        wt.Cell(1, c + 1).Range.Text = dt.Columns[c].ColumnName;

                    for (int i = 0; i < dt.Rows.Count; i++)
                        for (int c = 0; c < dt.Columns.Count; c++)
                            wt.Cell(i + 2, c + 1).Range.Text = dt.Rows[i][c]?.ToString() ?? string.Empty;

                    wt.Borders.Enable = 1;

                    rng = wt.Range;
                    rng.Collapse(Word.WdCollapseDirection.wdCollapseEnd);
                    rng.InsertParagraphAfter();
                }

                doc.SaveAs2(dlg.FileName);
                MessageBox.Show("Отчёт успешно сформирован.");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при формировании отчёта:\n{ex.Message}");
            }
            finally
            {
                try { doc?.Close(); } catch { }
                try { app?.Quit(); } catch { }
            }
        }

        private void LoadMaster()
        {
            dtMaster = ExecuteSelectToTable("SELECT * FROM Мастер");
            dtMaster.TableName = "Мастер";
            dgMaster.ItemsSource = dtMaster.DefaultView;
        }

        private void LoadDevice()
        {
            dtDevice = ExecuteSelectToTable("SELECT * FROM [Приборы в ремонте]");
            dtDevice.TableName = "Приборы в ремонте";
            dgDevice.ItemsSource = dtDevice.DefaultView;
        }

        private void LoadRepair()
        {
            dtRepair = ExecuteSelectToTable(@"
                SELECT
                    r.[Код ремонта],
                    p.[Название прибора],
                    m.[Фамилия мастера] + ' ' + m.[Имя мастера] + ' ' + m.[Отчество мастера] AS [Имя мастера],
                    r.[ФИО владельца прибора],
                    r.[Дата приема в ремонт],
                    r.[Вид поломки],
                    r.[Стоимость ремонта],
                    r.[Код прибора],
                    r.[Код мастера]
                FROM Ремонт r
                INNER JOIN [Приборы в ремонте] p
                    ON r.[Код прибора] = p.[Код прибора в ремонте]
                INNER JOIN Мастер m
                    ON r.[Код мастера] = m.[Код мастера]
            ");

            dtRepair.TableName = "Ремонт";
            dgRepair.ItemsSource = dtRepair.DefaultView;
        }

        private DataTable ExecuteSelectToTable(string sql)
        {
            DataTable dt = new DataTable();
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            using (SqlDataReader rdr = cmd.ExecuteReader())
                dt.Load(rdr);
            return dt;
        }

        private int ExecuteNonQuery(string sql, params SqlParameter[] p)
        {
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                if (p != null) cmd.Parameters.AddRange(p);
                return cmd.ExecuteNonQuery();
            }
        }

        private string GetPrimaryKeyColumn(string table)
        {
            if (table == "Мастер") return "Код мастера";
            if (table == "Приборы в ремонте") return "Код прибора в ремонте";
            if (table == "Ремонт") return "Код ремонта";
            return null;
        }

        private void InsertRecord(string table, System.Collections.Generic.Dictionary<string, object> values)
        {
            var cols = new System.Text.StringBuilder();
            var vals = new System.Text.StringBuilder();
            var parms = new System.Collections.Generic.List<SqlParameter>();
            int i = 0;

            foreach (var kv in values)
            {
                if (cols.Length > 0) { cols.Append(", "); vals.Append(", "); }
                string p = "@p" + i;
                cols.Append("[" + kv.Key + "]");
                vals.Append(p);
                parms.Add(new SqlParameter(p, kv.Value ?? DBNull.Value));
                i++;
            }

            string sql = $"INSERT INTO [{table}] ({cols}) VALUES ({vals})";
            ExecuteNonQuery(sql, parms.ToArray());
        }

        private void UpdateRecord(string table, DataRow row)
        {
            string pk = GetPrimaryKeyColumn(table);
            if (pk == null) return;

            var sets = new System.Text.StringBuilder();
            var parms = new System.Collections.Generic.List<SqlParameter>();

            foreach (DataColumn col in row.Table.Columns)
            {
                if (col.ColumnName == pk) continue;

                if (table == "Ремонт")
                {
                    if (col.ColumnName == "Имя мастера") continue;
                    if (col.ColumnName == "Название прибора") continue;
                }

                if (sets.Length > 0) sets.Append(", ");

                string p = "@" + col.ColumnName.Replace(" ", "_");
                parms.Add(new SqlParameter(p, row[col] ?? DBNull.Value));
                sets.Append("[" + col.ColumnName + "] = " + p);
            }

            parms.Add(new SqlParameter("@pk", row[pk]));

            string sql = $"UPDATE [{table}] SET {sets} WHERE [{pk}] = @pk";
            ExecuteNonQuery(sql, parms.ToArray());
        }

        private void DeleteRecord(string table, string pk, object val)
        {
            ExecuteNonQuery($"DELETE FROM [{table}] WHERE [{pk}] = @pk",
                new SqlParameter("@pk", val));
        }

        private void BtnAddMaster_Click(object s, RoutedEventArgs e)
        {
            AddWindow w = new AddWindow(dtMaster, conn);
            if (w.ShowDialog() == true)
            {
                InsertRecord("Мастер", w.NewValues);
                LoadMaster();
            }
        }

        private void BtnAddDevice_Click(object s, RoutedEventArgs e)
        {
            AddWindow w = new AddWindow(dtDevice, conn);
            if (w.ShowDialog() == true)
            {
                InsertRecord("Приборы в ремонте", w.NewValues);
                LoadDevice();
            }
        }

        private void BtnAddRepair_Click(object s, RoutedEventArgs e)
        {
            AddWindow w = new AddWindow(dtRepair, conn);
            if (w.ShowDialog() == true)
            {
                InsertRecord("Ремонт", w.NewValues);
                LoadRepair();
            }
        }

        private void BtnDeleteMaster_Click(object s, RoutedEventArgs e)
        {
            if (dgMaster.SelectedItem is DataRowView drv)
            {
                DeleteRecord("Мастер", "Код мастера", drv.Row["Код мастера"]);
                LoadMaster();
            }
        }

        private void BtnDeleteDevice_Click(object s, RoutedEventArgs e)
        {
            if (dgDevice.SelectedItem is DataRowView drv)
            {
                DeleteRecord("Приборы в ремонте", "Код прибора в ремонте", drv.Row["Код прибора в ремонте"]);
                LoadDevice();
            }
        }

        private void BtnDeleteRepair_Click(object s, RoutedEventArgs e)
        {
            if (dgRepair.SelectedItem is DataRowView drv)
            {
                DeleteRecord("Ремонт", "Код ремонта", drv.Row["Код ремонта"]);
                LoadRepair();
            }
        }

        private void dgMaster_CellEditEnding(object s, DataGridCellEditEndingEventArgs e)
        {
            pendingUpdate = dgMaster.SelectedItem as DataRowView;
        }

        private void dgDevice_CellEditEnding(object s, DataGridCellEditEndingEventArgs e)
        {
            pendingUpdate = dgDevice.SelectedItem as DataRowView;
        }

        private void dgRepair_CellEditEnding(object s, DataGridCellEditEndingEventArgs e)
        {
            pendingUpdate = dgRepair.SelectedItem as DataRowView;
        }

        private void dgMaster_CurrentCellChanged(object s, EventArgs e)
        {
            if (pendingUpdate != null)
            {
                UpdateRecord("Мастер", pendingUpdate.Row);
                pendingUpdate = null;
            }
        }

        private void dgDevice_CurrentCellChanged(object s, EventArgs e)
        {
            if (pendingUpdate != null)
            {
                UpdateRecord("Приборы в ремонте", pendingUpdate.Row);
                pendingUpdate = null;
            }
        }

        private void dgRepair_CurrentCellChanged(object s, EventArgs e)
        {
            if (pendingUpdate != null)
            {
                UpdateRecord("Ремонт", pendingUpdate.Row);
                pendingUpdate = null;
            }
        }

        private void tbSearchMaster_TextChanged(object s, TextChangedEventArgs e)
        {
            string t = tbSearchMaster.Text.Replace("'", "''");
            dtMaster.DefaultView.RowFilter =
                $"[Фамилия мастера] LIKE '%{t}%' OR [Имя мастера] LIKE '%{t}%' OR [Отчество мастера] LIKE '%{t}%'";
        }

        private void tbSearchDevice_TextChanged(object s, TextChangedEventArgs e)
        {
            string t = tbSearchDevice.Text.Replace("'", "''");
            dtDevice.DefaultView.RowFilter =
                $"[Название прибора] LIKE '%{t}%' OR [Тип прибора] LIKE '%{t}%'";
        }

        private void tbSearchRepair_TextChanged(object s, TextChangedEventArgs e)
        {
            string t = tbSearchRepair.Text.Replace("'", "''");
            dtRepair.DefaultView.RowFilter =
                $"[Имя мастера] LIKE '%{t}%' OR [Название прибора] LIKE '%{t}%' OR [Вид поломки] LIKE '%{t}%'";
        }
    }
}
