using System.ComponentModel;
using System.Drawing.Drawing2D;
using System.Globalization;
using Tyuiu.ShahurinRA.Sprint7.Project.V2.Lib;

namespace Tyuiu.ShahurinRA.Sprint7.Project.V2;

public sealed class MainForm_RA : Form
{
    private readonly string dataDirectory_RA = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Tyuiu.ShahurinRA", "Sprint7");
    private readonly RetailCsvRepository repository_RA;
    private RetailDataSet data_RA = new();
    private readonly MenuStrip menuMain_RA = new() { Name = "menuMain_RA" };
    private readonly ToolStrip toolBarMain_RA = new() { Name = "toolBarMain_RA", GripStyle = ToolStripGripStyle.Hidden, ImageScalingSize = new Size(20,20) };
    private readonly ToolTip toolTipMain_RA = new() { AutoPopDelay = 9000, InitialDelay = 350, ReshowDelay = 100 };
    private readonly TabControl tabsMain_RA = new() { Name = "tabsMain_RA", Dock = DockStyle.Fill };
    private readonly ToolStripStatusLabel statusText_RA = new() { Name = "statusText_RA", Spring = true, TextAlign = ContentAlignment.MiddleLeft };
    private readonly TextBox textSearch_RA = new() { Name = "textSearch_RA", Width = 220, PlaceholderText = "Поиск по таблице..." };
    private readonly ComboBox comboFilterField_RA = new() { Name = "comboFilterField_RA", Width = 160, DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly DataGridView gridOwners_RA = CreateGrid("gridOwners_RA");
    private readonly DataGridView gridStores_RA = CreateGrid("gridStores_RA");
    private readonly DataGridView gridSuppliers_RA = CreateGrid("gridSuppliers_RA");
    private readonly DataGridView gridDeliveries_RA = CreateGrid("gridDeliveries_RA");
    private readonly BindingSource sourceOwners_RA = new();
    private readonly BindingSource sourceStores_RA = new();
    private readonly BindingSource sourceSuppliers_RA = new();
    private readonly BindingSource sourceDeliveries_RA = new();
    private readonly Label labelStatistics_RA = new() { Name = "labelStatistics_RA", Dock = DockStyle.Top, AutoSize = true, Padding = new Padding(12), Font = new Font("Segoe UI", 10) };
    private readonly Panel panelChart_RA = new() { Name = "panelChart_RA", Dock = DockStyle.Fill, BackColor = Color.White, MinimumSize = new Size(300,220) };

    public MainForm_RA()
    {
        Name = "formRetailNetwork_RA"; Text = "Сеть магазинов — учёт и аналитика"; StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(900, 600); Size = new Size(1180, 760); Font = new Font("Segoe UI", 9); BackColor = Color.FromArgb(245,247,250);
        repository_RA = new RetailCsvRepository(dataDirectory_RA);
        BuildMenus_RA(); BuildToolbar_RA(); BuildTabs_RA();
        var status_RA = new StatusStrip { Name = "statusBar_RA", Dock = DockStyle.Bottom }; status_RA.Items.Add(statusText_RA);
        Controls.Add(tabsMain_RA); Controls.Add(toolBarMain_RA); Controls.Add(menuMain_RA); Controls.Add(status_RA); MainMenuStrip = menuMain_RA;
        panelChart_RA.Paint += DrawChart_RA; textSearch_RA.TextChanged += (_,_) => ApplySearch_RA(); comboFilterField_RA.SelectedIndexChanged += (_,_) => ApplySearch_RA();
        tabsMain_RA.SelectedIndexChanged += (_,_) => RefreshStatistics_RA(); LoadData_RA();
    }

    private static DataGridView CreateGrid(string name) => new() { Name = name, Dock = DockStyle.Fill, AllowUserToAddRows = false, AllowUserToDeleteRows = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, SelectionMode = DataGridViewSelectionMode.FullRowSelect, MultiSelect = false, RowHeadersVisible = false, BackgroundColor = Color.White, BorderStyle = BorderStyle.None, EditMode = DataGridViewEditMode.EditOnKeystrokeOrF2 };

    private void BuildMenus_RA()
    {
        var file_RA = new ToolStripMenuItem("Файл") { Name = "menuFile_RA" };
        file_RA.DropDownItems.Add(MenuItem_RA("Сохранить данные", "menuSave_RA", SaveData_RA)); file_RA.DropDownItems.Add(MenuItem_RA("Перечитать CSV", "menuReload_RA", LoadData_RA)); file_RA.DropDownItems.Add(new ToolStripSeparator()); file_RA.DropDownItems.Add(MenuItem_RA("Выход", "menuExit_RA", Close));
        var edit_RA = new ToolStripMenuItem("Данные") { Name = "menuData_RA" };
        edit_RA.DropDownItems.Add(MenuItem_RA("Добавить запись", "menuAdd_RA", AddRecord_RA)); edit_RA.DropDownItems.Add(MenuItem_RA("Удалить выбранную запись", "menuDelete_RA", DeleteRecord_RA));
        var help_RA = new ToolStripMenuItem("Справка") { Name = "menuHelp_RA" }; help_RA.DropDownItems.Add(MenuItem_RA("Руководство", "menuGuide_RA", ShowGuide_RA)); help_RA.DropDownItems.Add(MenuItem_RA("О программе", "menuAbout_RA", ShowAbout_RA));
        menuMain_RA.Items.AddRange([file_RA, edit_RA, help_RA]);
    }
    private ToolStripMenuItem MenuItem_RA(string text, string name, Action action) { var item = new ToolStripMenuItem(text) { Name = name }; item.Click += (_,_) => action(); return item; }
    private void BuildToolbar_RA()
    {
        AddToolButton_RA("Сохранить", "toolSave_RA", "Сохранить все таблицы в CSV", SaveData_RA);
        AddToolButton_RA("Обновить", "toolReload_RA", "Повторно загрузить данные из CSV", LoadData_RA);
        AddToolButton_RA("Добавить", "toolAdd_RA", "Добавить запись в открытую таблицу", AddRecord_RA);
        AddToolButton_RA("Удалить", "toolDelete_RA", "Удалить выбранную запись", DeleteRecord_RA);
        toolBarMain_RA.Items.Add(new ToolStripSeparator { Name = "toolSeparator_RA" });
        toolBarMain_RA.Items.Add(new ToolStripLabel("Найти:") { Name = "labelSearch_RA" });
        toolBarMain_RA.Items.Add(new ToolStripControlHost(textSearch_RA) { Name = "hostSearch_RA" });
        toolBarMain_RA.Items.Add(new ToolStripLabel("в поле") { Name = "labelFilter_RA" });
        toolBarMain_RA.Items.Add(new ToolStripControlHost(comboFilterField_RA) { Name = "hostFilterField_RA" });
        var guide_RA = new ToolStripButton("Справка") { Name = "toolGuide_RA", ToolTipText = "Открыть краткое руководство", Tag = (Action)ShowGuide_RA }; toolBarMain_RA.Items.Add(guide_RA);
        toolBarMain_RA.ItemClicked += (_,e) => (e.ClickedItem?.Tag as Action)?.Invoke();
    }
    private void AddToolButton_RA(string text, string name, string tip, Action action)
    {
        var button = new ToolStripButton(text) { Name = name, ToolTipText = tip, DisplayStyle = ToolStripItemDisplayStyle.Text, Tag = action };
        toolTipMain_RA.SetToolTip(toolBarMain_RA, tip); toolBarMain_RA.Items.Add(button); button.Click += (_,_) => action();
    }
    private void BuildTabs_RA()
    {
        tabsMain_RA.TabPages.Add(BuildTablePage_RA("Владельцы", "pageOwners_RA", gridOwners_RA, [("Id", "ID"), ("FullName", "ФИО"), ("Address", "Адрес"), ("Phone", "Телефон"), ("Capital", "Капитал")]));
        tabsMain_RA.TabPages.Add(BuildTablePage_RA("Магазины", "pageStores_RA", gridStores_RA, [("Id", "ID"), ("Name", "Название"), ("Address", "Адрес"), ("Phone", "Телефон"), ("OwnerId", "ID владельца")]));
        tabsMain_RA.TabPages.Add(BuildTablePage_RA("Поставщики", "pageSuppliers_RA", gridSuppliers_RA, [("Id", "ID"), ("Name", "Название"), ("Address", "Адрес"), ("Phone", "Телефон")]));
        tabsMain_RA.TabPages.Add(BuildTablePage_RA("Поставки", "pageDeliveries_RA", gridDeliveries_RA, [("Id", "ID"), ("SupplierId", "ID поставщика"), ("StoreId", "ID магазина"), ("Cost", "Стоимость"), ("Date", "Дата"), ("Description", "Описание")]));
        var pageStats_RA = new TabPage("Статистика и график") { Name = "pageStatistics_RA", Padding = new Padding(12) };
        var layout_RA = new TableLayoutPanel { Name = "layoutStatistics_RA", Dock = DockStyle.Fill, RowCount = 2, ColumnCount = 1 }; layout_RA.RowStyles.Add(new RowStyle(SizeType.AutoSize)); layout_RA.RowStyles.Add(new RowStyle(SizeType.Percent,100)); layout_RA.Controls.Add(labelStatistics_RA,0,0); layout_RA.Controls.Add(panelChart_RA,0,1); pageStats_RA.Controls.Add(layout_RA); tabsMain_RA.TabPages.Add(pageStats_RA);
    }
    private TabPage BuildTablePage_RA(string title, string name, DataGridView grid, (string property,string title)[] columns)
    {
        var page = new TabPage(title) { Name = name, Padding = new Padding(8) };
        foreach (var column in columns) grid.Columns.Add(new DataGridViewTextBoxColumn { Name = $"column{column.property}_RA", DataPropertyName = column.property, HeaderText = column.title, SortMode = DataGridViewColumnSortMode.Automatic });
        grid.CellValidating += ValidateCell_RA; grid.DataError += (_,e) => { e.ThrowException = false; statusText_RA.Text = "Некорректное значение в ячейке."; };
        toolTipMain_RA.SetToolTip(grid, "Дважды щёлкните ячейку, чтобы отредактировать. Нажмите заголовок, чтобы отсортировать."); page.Controls.Add(grid); return page;
    }
    private void LoadData_RA()
    {
        try
        {
            Directory.CreateDirectory(dataDirectory_RA); CopySeed_RA(); data_RA = repository_RA.LoadAll(); BindData_RA(); statusText_RA.Text = $"Данные загружены из {dataDirectory_RA}"; RefreshStatistics_RA();
        }
        catch (Exception ex) { MessageBox.Show(this, "Не удалось загрузить CSV: " + ex.Message, "Ошибка чтения", MessageBoxButtons.OK, MessageBoxIcon.Error); }
    }
    private void CopySeed_RA()
    {
        var seedFolder = Path.Combine(AppContext.BaseDirectory, "SeedData");
        foreach (var file in new[] { "Owners.csv", "Stores.csv", "Suppliers.csv", "Deliveries.csv" })
        { var target = Path.Combine(dataDirectory_RA,file); var seed = Path.Combine(seedFolder,file); if (!File.Exists(target) && File.Exists(seed)) File.Copy(seed,target); }
    }
    private void BindData_RA()
    {
        sourceOwners_RA.DataSource = new BindingList<Owner>(data_RA.Owners); gridOwners_RA.DataSource = sourceOwners_RA;
        sourceStores_RA.DataSource = new BindingList<Store>(data_RA.Stores); gridStores_RA.DataSource = sourceStores_RA;
        sourceSuppliers_RA.DataSource = new BindingList<Supplier>(data_RA.Suppliers); gridSuppliers_RA.DataSource = sourceSuppliers_RA;
        sourceDeliveries_RA.DataSource = new BindingList<Delivery>(data_RA.Deliveries); gridDeliveries_RA.DataSource = sourceDeliveries_RA;
        UpdateFilterFields_RA(); ApplySearch_RA();
    }
    private void SaveData_RA()
    {
        try
        {
            CommitEdits_RA(); var errors = RetailValidation.Validate(data_RA); if (errors.Count > 0) { MessageBox.Show(this,string.Join(Environment.NewLine,errors),"Проверьте данные",MessageBoxButtons.OK,MessageBoxIcon.Warning); return; }
            repository_RA.SaveAll(data_RA); statusText_RA.Text = "Все таблицы сохранены в CSV."; RefreshStatistics_RA();
        }
        catch (Exception ex) { MessageBox.Show(this,"Не удалось сохранить CSV: " + ex.Message,"Ошибка записи",MessageBoxButtons.OK,MessageBoxIcon.Error); }
    }
    private void CommitEdits_RA() { gridOwners_RA.EndEdit(); gridStores_RA.EndEdit(); gridSuppliers_RA.EndEdit(); gridDeliveries_RA.EndEdit(); sourceOwners_RA.EndEdit(); sourceStores_RA.EndEdit(); sourceSuppliers_RA.EndEdit(); sourceDeliveries_RA.EndEdit(); }
    private void AddRecord_RA()
    {
        CommitEdits_RA();
        switch (tabsMain_RA.SelectedIndex)
        {
            case 0: data_RA.Owners.Add(new Owner { Id = NextId(data_RA.Owners.Select(x=>x.Id)), FullName="Новый владелец" }); BindData_RA(); gridOwners_RA.CurrentCell = gridOwners_RA.Rows[^1].Cells[1]; break;
            case 1: data_RA.Stores.Add(new Store { Id = NextId(data_RA.Stores.Select(x=>x.Id)), Name="Новый магазин", OwnerId=data_RA.Owners.FirstOrDefault()?.Id ?? 0 }); BindData_RA(); gridStores_RA.CurrentCell=gridStores_RA.Rows[^1].Cells[1]; break;
            case 2: data_RA.Suppliers.Add(new Supplier { Id=NextId(data_RA.Suppliers.Select(x=>x.Id)), Name="Новый поставщик" }); BindData_RA(); gridSuppliers_RA.CurrentCell=gridSuppliers_RA.Rows[^1].Cells[1]; break;
            case 3: data_RA.Deliveries.Add(new Delivery { Id=NextId(data_RA.Deliveries.Select(x=>x.Id)), SupplierId=data_RA.Suppliers.FirstOrDefault()?.Id ?? 0, StoreId=data_RA.Stores.FirstOrDefault()?.Id ?? 0, Date=DateTime.Today, Description="Новая поставка" }); BindData_RA(); gridDeliveries_RA.CurrentCell=gridDeliveries_RA.Rows[^1].Cells[3]; break;
            default: statusText_RA.Text="Выберите одну из таблиц для добавления записи."; return;
        }
        statusText_RA.Text="Добавлена строка; заполните поля и сохраните изменения.";
    }
    private void DeleteRecord_RA()
    {
        var grid = ActiveGrid_RA(); if (grid?.CurrentRow?.DataBoundItem is null) { statusText_RA.Text="Сначала выберите строку."; return; }
        var answer = MessageBox.Show(this,"Удалить выбранную запись?","Подтверждение",MessageBoxButtons.YesNo,MessageBoxIcon.Question); if(answer!=DialogResult.Yes) return;
        switch(tabsMain_RA.SelectedIndex) { case 0: data_RA.Owners.Remove((Owner)grid.CurrentRow.DataBoundItem); break; case 1: data_RA.Stores.Remove((Store)grid.CurrentRow.DataBoundItem); break; case 2: data_RA.Suppliers.Remove((Supplier)grid.CurrentRow.DataBoundItem); break; case 3: data_RA.Deliveries.Remove((Delivery)grid.CurrentRow.DataBoundItem); break; }
        BindData_RA(); statusText_RA.Text="Строка удалена. Сохраните изменения в CSV.";
    }
    private void ApplySearch_RA()
    {
        var grid=ActiveGrid_RA(); if(grid is null) return; var query=textSearch_RA.Text.Trim(); var field=comboFilterField_RA.SelectedItem as string;
        foreach(DataGridViewRow row in grid.Rows) { var cells=field is null || field=="Все поля" ? row.Cells.Cast<DataGridViewCell>() : row.Cells.Cast<DataGridViewCell>().Where(c=>grid.Columns[c.ColumnIndex].HeaderText==field); var visible=string.IsNullOrEmpty(query)||cells.Any(c=>Convert.ToString(c.Value,CultureInfo.CurrentCulture)?.Contains(query,StringComparison.CurrentCultureIgnoreCase)==true); if(row.Visible!=visible) row.Visible=visible; }
    }
    private void UpdateFilterFields_RA()
    {
        var grid=ActiveGrid_RA(); comboFilterField_RA.Items.Clear(); comboFilterField_RA.Items.Add("Все поля"); if(grid is not null) comboFilterField_RA.Items.AddRange(grid.Columns.Cast<DataGridViewColumn>().Select(c=>c.HeaderText).Cast<object>().ToArray()); comboFilterField_RA.SelectedIndex=0;
    }
    private void ValidateCell_RA(object? sender, DataGridViewCellValidatingEventArgs e)
    {
        var grid=(DataGridView)sender!; var prop=grid.Columns[e.ColumnIndex].DataPropertyName; var numeric=prop is "Id" or "OwnerId" or "SupplierId" or "StoreId" or "Capital" or "Cost";
        if(numeric && e.FormattedValue is string value && value.Length>0 && !decimal.TryParse(value,NumberStyles.Number,CultureInfo.CurrentCulture,out _)) { e.Cancel=true; statusText_RA.Text="Введите число; десятичный разделитель зависит от настроек Windows."; }
    }
    private void RefreshStatistics_RA()
    {
        var stats=RetailStatistics.Calculate(data_RA.Deliveries.Select(x=>x.Cost));
        labelStatistics_RA.Text=$"Магазинов: {data_RA.Stores.Count}    Владельцев: {data_RA.Owners.Count}    Поставщиков: {data_RA.Suppliers.Count}    Поставок: {stats.Count}\nСтоимость поставок — сумма: {stats.Sum:N2}; среднее: {stats.Average:N2}; минимум: {stats.Min:N2}; максимум: {stats.Max:N2}\nCSV-файлы: {dataDirectory_RA}";
        panelChart_RA.Invalidate();
    }
    private void DrawChart_RA(object? sender, PaintEventArgs e)
    {
        var g=e.Graphics; g.SmoothingMode=SmoothingMode.AntiAlias; g.Clear(Color.White); var totals=data_RA.Stores.Select(s=>(s.Name,Total:data_RA.Deliveries.Where(d=>d.StoreId==s.Id).Sum(d=>d.Cost))).ToArray();
        if(totals.Length==0){g.DrawString("Добавьте магазины и поставки, чтобы увидеть диаграмму.",Font,Brushes.DimGray,new PointF(20,25));return;}
        var left=70f; var top=30f; var bottom=panelChart_RA.Height-55f; var chartHeight=Math.Max(1,bottom-top); var max=Math.Max(1m,totals.Max(x=>x.Total)); using var axis=new Pen(Color.Gray); g.DrawLine(axis,left,top,left,bottom); g.DrawLine(axis,left,bottom,panelChart_RA.Width-20,bottom);
        var slot=(panelChart_RA.Width-left-25)/Math.Max(1,totals.Length); for(var i=0;i<totals.Length;i++){var h=(float)(totals[i].Total/max)*(chartHeight-25);var x=left+i*slot+slot*.18f;var w=Math.Max(6,slot*.62f);using var brush=new SolidBrush(Color.FromArgb(55,126,184));g.FillRectangle(brush,x,bottom-h,w,h);g.DrawString(totals[i].Total.ToString("N0"),Font,Brushes.Black,x,bottom-h-19);g.DrawString(Shorten_RA(totals[i].Name,12),Font,Brushes.Black,x,bottom+5);}
        g.DrawString("Стоимость поставок по магазинам",new Font(Font,FontStyle.Bold),Brushes.Black,left,5);
    }
    private static string Shorten_RA(string text,int n)=>text.Length>n?text[..(n-1)]+"…":text;
    private void ShowGuide_RA()=>MessageBox.Show(this,"1. Выберите вкладку: владельцы, магазины, поставщики или поставки.\n2. Дважды щёлкните ячейку, чтобы изменить значение.\n3. Используйте «Добавить» и «Удалить» для управления строками.\n4. Поиск работает по всем полям или по выбранному столбцу. Нажмите заголовок для сортировки.\n5. Нажмите «Сохранить», чтобы записать изменения в CSV.\n6. Вкладка «Статистика и график» показывает сводные показатели и стоимость поставок по магазинам.\n\nCSV находятся в: "+dataDirectory_RA,"Краткое руководство",MessageBoxButtons.OK,MessageBoxIcon.Information);
    private void ShowAbout_RA()=>MessageBox.Show(this,"Tyuiu.ShahurinRA.Sprint7 — учёт сети магазинов.\nВариант 2. Данные хранятся в CSV-файлах.","О программе",MessageBoxButtons.OK,MessageBoxIcon.Information);
    private DataGridView? ActiveGrid_RA()=>tabsMain_RA.SelectedIndex switch{0=>gridOwners_RA,1=>gridStores_RA,2=>gridSuppliers_RA,3=>gridDeliveries_RA,_=>null};
    private static int NextId(IEnumerable<int> ids)=>ids.DefaultIfEmpty(0).Max()+1;
}
