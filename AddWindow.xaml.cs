using System;
using System.Data;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Data.SqlClient;

namespace Lab28
{
    public partial class AddWindow : Window
    {
        private DataTable table;
        private SqlConnection conn;

        public System.Collections.Generic.Dictionary<string, object> NewValues { get; private set; }
            = new System.Collections.Generic.Dictionary<string, object>();

        public AddWindow(DataTable dt, SqlConnection conn)
        {
            InitializeComponent();
            this.conn = conn;
            table = dt;

            foreach (DataColumn col in table.Columns)
            {
                if (IsHiddenColumn(col))
                    continue;

                StackPanel sp = new StackPanel
                {
                    Orientation = Orientation.Vertical,
                    Margin = new Thickness(0, 5, 0, 5)
                };

                sp.Children.Add(new TextBlock
                {
                    Text = col.ColumnName,
                    FontWeight = FontWeights.Bold
                });

                if (table.TableName == "Ремонт" && col.ColumnName == "Код мастера")
                {
                    ComboBox cb = new ComboBox
                    {
                        Tag = col.ColumnName,
                        DisplayMemberPath = "Имя",
                        SelectedValuePath = "Код мастера",
                        ItemsSource = LoadFK(
                            "SELECT [Код мастера], [Фамилия мастера] + ' ' + [Отчество мастера] AS Имя FROM Мастер"
                        ).DefaultView
                    };
                    cb.SelectedIndex = -1;
                    sp.Children.Add(cb);
                    FieldsPanel.Children.Add(sp);
                    continue;
                }

                if (table.TableName == "Ремонт" && col.ColumnName == "Код прибора")
                {
                    ComboBox cb = new ComboBox
                    {
                        Tag = col.ColumnName,
                        DisplayMemberPath = "Название",
                        SelectedValuePath = "Код прибора в ремонте",
                        ItemsSource = LoadFK(
                            "SELECT [Код прибора в ремонте], [Название прибора] AS Название FROM [Приборы в ремонте]"
                        ).DefaultView
                    };
                    cb.SelectedIndex = -1;
                    sp.Children.Add(cb);
                    FieldsPanel.Children.Add(sp);
                    continue;
                }

                if (col.DataType == typeof(DateTime) || col.ColumnName.Contains("Дата"))
                {
                    DatePicker dp = new DatePicker
                    {
                        Tag = col.ColumnName
                    };
                    sp.Children.Add(dp);
                    FieldsPanel.Children.Add(sp);
                    continue;
                }

                TextBox tb = new TextBox
                {
                    Tag = col.ColumnName
                };
                sp.Children.Add(tb);
                FieldsPanel.Children.Add(sp);
            }
        }

        private bool IsHiddenColumn(DataColumn col)
        {
            if (table.TableName == "Мастер" && col.ColumnName == "Код мастера") return true;
            if (table.TableName == "Приборы в ремонте" && col.ColumnName == "Код прибора в ремонте") return true;
            if (table.TableName == "Ремонт" && col.ColumnName == "Код ремонта") return true;
            if (table.TableName == "Ремонт" && col.ColumnName == "Имя мастера") return true;
            if (table.TableName == "Ремонт" && col.ColumnName == "Название прибора") return true;
            return false;
        }

        private DataTable LoadFK(string sql)
        {
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            using (SqlDataReader rdr = cmd.ExecuteReader())
            {
                DataTable dt = new DataTable();
                dt.Load(rdr);
                return dt;
            }
        }

        private bool ValidateInput()
        {
            foreach (StackPanel sp in FieldsPanel.Children)
            {
                foreach (var c in sp.Children)
                {
                    if (c is TextBox tb)
                    {
                        if (string.IsNullOrWhiteSpace(tb.Text))
                        {
                            MessageBox.Show("Заполните поле: " + tb.Tag);
                            return false;
                        }

                        if (tb.Tag.ToString() == "Разряд мастера")
                        {
                            if (!int.TryParse(tb.Text, out int r) || r < 1 || r > 6)
                            {
                                MessageBox.Show("Разряд мастера должен быть числом от 1 до 6");
                                return false;
                            }
                        }

                        if (tb.Tag.ToString() == "Стоимость ремонта")
                        {
                            if (!decimal.TryParse(tb.Text, out decimal s) || s <= 0)
                            {
                                MessageBox.Show("Стоимость ремонта должна быть положительным числом");
                                return false;
                            }
                        }
                    }

                    if (c is DatePicker dp)
                    {
                        if (dp.SelectedDate == null)
                        {
                            MessageBox.Show("Выберите дату: " + dp.Tag);
                            return false;
                        }
                    }

                    if (c is ComboBox cb)
                    {
                        if (cb.SelectedValue == null)
                        {
                            MessageBox.Show("Выберите значение: " + cb.Tag);
                            return false;
                        }
                    }
                }
            }

            return true;
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateInput())
                return;

            NewValues.Clear();

            foreach (StackPanel sp in FieldsPanel.Children)
            {
                foreach (var c in sp.Children)
                {
                    if (c is TextBox tb)
                    {
                        string col = tb.Tag.ToString();
                        NewValues[col] = tb.Text.Trim();
                    }

                    if (c is DatePicker dp)
                    {
                        string col = dp.Tag.ToString();
                        NewValues[col] = dp.SelectedDate;
                    }

                    if (c is ComboBox cb)
                    {
                        string col = cb.Tag.ToString();
                        NewValues[col] = cb.SelectedValue;
                    }
                }
            }

            DialogResult = true;
            Close();
        }
    }
}
