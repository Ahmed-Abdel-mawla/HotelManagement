namespace WindowsFormsApp1
{
    partial class MainForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            this.pnlSidebar = new System.Windows.Forms.Panel();
            this.btnClients = new System.Windows.Forms.Button();
            this.btnStaff = new System.Windows.Forms.Button();
            this.btnRooms = new System.Windows.Forms.Button();
            this.btnReservations = new System.Windows.Forms.Button();
            this.btnOverview = new System.Windows.Forms.Button();
            this.lblHotelTitle = new System.Windows.Forms.Label();
            this.pnlContent = new System.Windows.Forms.Panel();
            this.lblRecentTitle = new System.Windows.Forms.Label();
            this.dgvRecentReservations = new System.Windows.Forms.DataGridView();
            this.colReservation = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colClient = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRoom = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDates = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tlpQuickAccess = new System.Windows.Forms.TableLayoutPanel();
            this.pnlQuickStaff = new System.Windows.Forms.Panel();
            this.lblQuickStaffNote = new System.Windows.Forms.Label();
            this.lblQuickStaff = new System.Windows.Forms.Label();
            this.pnlQuickRooms = new System.Windows.Forms.Panel();
            this.lblQuickRoomsNote = new System.Windows.Forms.Label();
            this.lblQuickRooms = new System.Windows.Forms.Label();
            this.pnlQuickReservations = new System.Windows.Forms.Panel();
            this.lblQuickReservationsNote = new System.Windows.Forms.Label();
            this.lblQuickReservations = new System.Windows.Forms.Label();
            this.pnlQuickAddClient = new System.Windows.Forms.Panel();
            this.lblQuickAddClientNote = new System.Windows.Forms.Label();
            this.lblQuickAddClient = new System.Windows.Forms.Label();
            this.lblQuickNote = new System.Windows.Forms.Label();
            this.lblQuickTitle = new System.Windows.Forms.Label();
            this.tlpSummary = new System.Windows.Forms.TableLayoutPanel();
            this.pnlReservationsCard = new System.Windows.Forms.Panel();
            this.lblReservationsCount = new System.Windows.Forms.Label();
            this.lblReservations = new System.Windows.Forms.Label();
            this.pnlRoomCard = new System.Windows.Forms.Panel();
            this.lblRoomsCount = new System.Windows.Forms.Label();
            this.lblRoom = new System.Windows.Forms.Label();
            this.pnlClientCard = new System.Windows.Forms.Panel();
            this.lblClientsCount = new System.Windows.Forms.Label();
            this.lblClients = new System.Windows.Forms.Label();
            this.lblPageSubtitle = new System.Windows.Forms.Label();
            this.lblPageTitle = new System.Windows.Forms.Label();
            this.pnlSidebar.SuspendLayout();
            this.pnlContent.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRecentReservations)).BeginInit();
            this.tlpQuickAccess.SuspendLayout();
            this.pnlQuickStaff.SuspendLayout();
            this.pnlQuickRooms.SuspendLayout();
            this.pnlQuickReservations.SuspendLayout();
            this.pnlQuickAddClient.SuspendLayout();
            this.tlpSummary.SuspendLayout();
            this.pnlReservationsCard.SuspendLayout();
            this.pnlRoomCard.SuspendLayout();
            this.pnlClientCard.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlSidebar
            // 
            this.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(31)))), ((int)(((byte)(33)))));
            this.pnlSidebar.Controls.Add(this.btnClients);
            this.pnlSidebar.Controls.Add(this.btnStaff);
            this.pnlSidebar.Controls.Add(this.btnRooms);
            this.pnlSidebar.Controls.Add(this.btnReservations);
            this.pnlSidebar.Controls.Add(this.btnOverview);
            this.pnlSidebar.Controls.Add(this.lblHotelTitle);
            this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSidebar.Location = new System.Drawing.Point(0, 0);
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.Size = new System.Drawing.Size(230, 645);
            this.pnlSidebar.TabIndex = 1;
            // 
            // btnClients
            // 
            this.btnClients.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(31)))), ((int)(((byte)(33)))));
            this.btnClients.FlatAppearance.BorderSize = 0;
            this.btnClients.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClients.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClients.ForeColor = System.Drawing.Color.White;
            this.btnClients.Location = new System.Drawing.Point(16, 221);
            this.btnClients.Name = "btnClients";
            this.btnClients.Padding = new System.Windows.Forms.Padding(16, 0, 0, 0);
            this.btnClients.Size = new System.Drawing.Size(198, 44);
            this.btnClients.TabIndex = 7;
            this.btnClients.Text = "Clients";
            this.btnClients.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnClients.UseVisualStyleBackColor = false;
            // 
            // btnStaff
            // 
            this.btnStaff.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(31)))), ((int)(((byte)(33)))));
            this.btnStaff.FlatAppearance.BorderSize = 0;
            this.btnStaff.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStaff.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnStaff.ForeColor = System.Drawing.Color.White;
            this.btnStaff.Location = new System.Drawing.Point(16, 323);
            this.btnStaff.Name = "btnStaff";
            this.btnStaff.Padding = new System.Windows.Forms.Padding(16, 0, 0, 0);
            this.btnStaff.Size = new System.Drawing.Size(198, 44);
            this.btnStaff.TabIndex = 6;
            this.btnStaff.Text = "Staff";
            this.btnStaff.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnStaff.UseVisualStyleBackColor = false;
            // 
            // btnRooms
            // 
            this.btnRooms.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(31)))), ((int)(((byte)(33)))));
            this.btnRooms.FlatAppearance.BorderSize = 0;
            this.btnRooms.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRooms.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRooms.ForeColor = System.Drawing.Color.White;
            this.btnRooms.Location = new System.Drawing.Point(16, 271);
            this.btnRooms.Name = "btnRooms";
            this.btnRooms.Padding = new System.Windows.Forms.Padding(16, 0, 0, 0);
            this.btnRooms.Size = new System.Drawing.Size(198, 44);
            this.btnRooms.TabIndex = 5;
            this.btnRooms.Text = "Rooms";
            this.btnRooms.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnRooms.UseVisualStyleBackColor = false;
            // 
            // btnReservations
            // 
            this.btnReservations.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(31)))), ((int)(((byte)(33)))));
            this.btnReservations.FlatAppearance.BorderSize = 0;
            this.btnReservations.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReservations.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnReservations.ForeColor = System.Drawing.Color.White;
            this.btnReservations.Location = new System.Drawing.Point(16, 167);
            this.btnReservations.Name = "btnReservations";
            this.btnReservations.Padding = new System.Windows.Forms.Padding(16, 0, 0, 0);
            this.btnReservations.Size = new System.Drawing.Size(198, 44);
            this.btnReservations.TabIndex = 4;
            this.btnReservations.Text = "Reservations";
            this.btnReservations.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnReservations.UseVisualStyleBackColor = false;
            // 
            // btnOverview
            // 
            this.btnOverview.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(58)))), ((int)(((byte)(81)))), ((int)(((byte)(76)))));
            this.btnOverview.FlatAppearance.BorderSize = 0;
            this.btnOverview.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOverview.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnOverview.ForeColor = System.Drawing.Color.White;
            this.btnOverview.Location = new System.Drawing.Point(16, 115);
            this.btnOverview.Name = "btnOverview";
            this.btnOverview.Padding = new System.Windows.Forms.Padding(16, 0, 0, 0);
            this.btnOverview.Size = new System.Drawing.Size(198, 44);
            this.btnOverview.TabIndex = 3;
            this.btnOverview.Text = "Overview";
            this.btnOverview.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnOverview.UseVisualStyleBackColor = false;
            // 
            // lblHotelTitle
            // 
            this.lblHotelTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblHotelTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHotelTitle.ForeColor = System.Drawing.Color.Transparent;
            this.lblHotelTitle.Location = new System.Drawing.Point(12, 27);
            this.lblHotelTitle.Name = "lblHotelTitle";
            this.lblHotelTitle.Size = new System.Drawing.Size(190, 50);
            this.lblHotelTitle.TabIndex = 2;
            this.lblHotelTitle.Text = "Hotel Management";
            this.lblHotelTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlContent
            // 
            this.pnlContent.AutoSize = true;
            this.pnlContent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(247)))), ((int)(((byte)(246)))));
            this.pnlContent.Controls.Add(this.lblRecentTitle);
            this.pnlContent.Controls.Add(this.dgvRecentReservations);
            this.pnlContent.Controls.Add(this.tlpQuickAccess);
            this.pnlContent.Controls.Add(this.lblQuickNote);
            this.pnlContent.Controls.Add(this.lblQuickTitle);
            this.pnlContent.Controls.Add(this.tlpSummary);
            this.pnlContent.Controls.Add(this.lblPageSubtitle);
            this.pnlContent.Controls.Add(this.lblPageTitle);
            this.pnlContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContent.Location = new System.Drawing.Point(230, 0);
            this.pnlContent.Margin = new System.Windows.Forms.Padding(6, 0, 0, 0);
            this.pnlContent.Name = "pnlContent";
            this.pnlContent.Size = new System.Drawing.Size(570, 645);
            this.pnlContent.TabIndex = 2;
            this.pnlContent.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlContent_Paint);
            // 
            // lblRecentTitle
            // 
            this.lblRecentTitle.AutoSize = true;
            this.lblRecentTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblRecentTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRecentTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(31)))), ((int)(((byte)(33)))));
            this.lblRecentTitle.Location = new System.Drawing.Point(32, 470);
            this.lblRecentTitle.Name = "lblRecentTitle";
            this.lblRecentTitle.Size = new System.Drawing.Size(160, 21);
            this.lblRecentTitle.TabIndex = 7;
            this.lblRecentTitle.Text = "Recent reservations";
            // 
            // dgvRecentReservations
            // 
            this.dgvRecentReservations.AllowUserToAddRows = false;
            this.dgvRecentReservations.AllowUserToDeleteRows = false;
            this.dgvRecentReservations.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvRecentReservations.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvRecentReservations.BackgroundColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(247)))), ((int)(((byte)(246)))));
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(88)))), ((int)(((byte)(82)))), ((int)(((byte)(84)))));
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(247)))), ((int)(((byte)(246)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvRecentReservations.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.dgvRecentReservations.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvRecentReservations.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colReservation,
            this.colClient,
            this.colRoom,
            this.colDates});
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Tahoma", 8F);
            dataGridViewCellStyle4.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvRecentReservations.DefaultCellStyle = dataGridViewCellStyle4;
            this.dgvRecentReservations.EnableHeadersVisualStyles = false;
            this.dgvRecentReservations.Location = new System.Drawing.Point(32, 494);
            this.dgvRecentReservations.Name = "dgvRecentReservations";
            this.dgvRecentReservations.ReadOnly = true;
            this.dgvRecentReservations.RowHeadersVisible = false;
            this.dgvRecentReservations.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvRecentReservations.Size = new System.Drawing.Size(506, 150);
            this.dgvRecentReservations.TabIndex = 6;
            // 
            // colReservation
            // 
            this.colReservation.HeaderText = " Reservation";
            this.colReservation.Name = "colReservation";
            this.colReservation.ReadOnly = true;
            // 
            // colClient
            // 
            this.colClient.HeaderText = "Client";
            this.colClient.Name = "colClient";
            this.colClient.ReadOnly = true;
            // 
            // colRoom
            // 
            this.colRoom.HeaderText = "Room";
            this.colRoom.Name = "colRoom";
            this.colRoom.ReadOnly = true;
            // 
            // colDates
            // 
            this.colDates.HeaderText = "Check-in / Check-out";
            this.colDates.Name = "colDates";
            this.colDates.ReadOnly = true;
            // 
            // tlpQuickAccess
            // 
            this.tlpQuickAccess.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tlpQuickAccess.BackColor = System.Drawing.Color.White;
            this.tlpQuickAccess.ColumnCount = 2;
            this.tlpQuickAccess.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpQuickAccess.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpQuickAccess.Controls.Add(this.pnlQuickStaff, 1, 1);
            this.tlpQuickAccess.Controls.Add(this.pnlQuickRooms, 0, 1);
            this.tlpQuickAccess.Controls.Add(this.pnlQuickReservations, 1, 0);
            this.tlpQuickAccess.Controls.Add(this.pnlQuickAddClient, 0, 0);
            this.tlpQuickAccess.Location = new System.Drawing.Point(32, 321);
            this.tlpQuickAccess.Name = "tlpQuickAccess";
            this.tlpQuickAccess.RowCount = 2;
            this.tlpQuickAccess.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpQuickAccess.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpQuickAccess.Size = new System.Drawing.Size(506, 128);
            this.tlpQuickAccess.TabIndex = 5;
            // 
            // pnlQuickStaff
            // 
            this.pnlQuickStaff.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(247)))), ((int)(((byte)(246)))));
            this.pnlQuickStaff.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlQuickStaff.Controls.Add(this.lblQuickStaffNote);
            this.pnlQuickStaff.Controls.Add(this.lblQuickStaff);
            this.pnlQuickStaff.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlQuickStaff.Location = new System.Drawing.Point(259, 70);
            this.pnlQuickStaff.Margin = new System.Windows.Forms.Padding(6, 6, 0, 0);
            this.pnlQuickStaff.Name = "pnlQuickStaff";
            this.pnlQuickStaff.Size = new System.Drawing.Size(247, 58);
            this.pnlQuickStaff.TabIndex = 3;
            // 
            // lblQuickStaffNote
            // 
            this.lblQuickStaffNote.AutoSize = true;
            this.lblQuickStaffNote.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblQuickStaffNote.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(88)))), ((int)(((byte)(82)))), ((int)(((byte)(84)))));
            this.lblQuickStaffNote.Location = new System.Drawing.Point(12, 32);
            this.lblQuickStaffNote.Name = "lblQuickStaffNote";
            this.lblQuickStaffNote.Size = new System.Drawing.Size(83, 17);
            this.lblQuickStaffNote.TabIndex = 2;
            this.lblQuickStaffNote.Text = "Staff records";
            // 
            // lblQuickStaff
            // 
            this.lblQuickStaff.AutoSize = true;
            this.lblQuickStaff.BackColor = System.Drawing.Color.Transparent;
            this.lblQuickStaff.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblQuickStaff.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(31)))), ((int)(((byte)(33)))));
            this.lblQuickStaff.Location = new System.Drawing.Point(12, 10);
            this.lblQuickStaff.Name = "lblQuickStaff";
            this.lblQuickStaff.Size = new System.Drawing.Size(37, 17);
            this.lblQuickStaff.TabIndex = 1;
            this.lblQuickStaff.Text = "Staff";
            // 
            // pnlQuickRooms
            // 
            this.pnlQuickRooms.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(247)))), ((int)(((byte)(246)))));
            this.pnlQuickRooms.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlQuickRooms.Controls.Add(this.lblQuickRoomsNote);
            this.pnlQuickRooms.Controls.Add(this.lblQuickRooms);
            this.pnlQuickRooms.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlQuickRooms.Location = new System.Drawing.Point(0, 70);
            this.pnlQuickRooms.Margin = new System.Windows.Forms.Padding(0, 6, 6, 0);
            this.pnlQuickRooms.Name = "pnlQuickRooms";
            this.pnlQuickRooms.Size = new System.Drawing.Size(247, 58);
            this.pnlQuickRooms.TabIndex = 2;
            // 
            // lblQuickRoomsNote
            // 
            this.lblQuickRoomsNote.AutoSize = true;
            this.lblQuickRoomsNote.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblQuickRoomsNote.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(88)))), ((int)(((byte)(82)))), ((int)(((byte)(84)))));
            this.lblQuickRoomsNote.Location = new System.Drawing.Point(12, 32);
            this.lblQuickRoomsNote.Name = "lblQuickRoomsNote";
            this.lblQuickRoomsNote.Size = new System.Drawing.Size(92, 17);
            this.lblQuickRoomsNote.TabIndex = 2;
            this.lblQuickRoomsNote.Text = "Room records";
            // 
            // lblQuickRooms
            // 
            this.lblQuickRooms.AutoSize = true;
            this.lblQuickRooms.BackColor = System.Drawing.Color.Transparent;
            this.lblQuickRooms.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblQuickRooms.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(31)))), ((int)(((byte)(33)))));
            this.lblQuickRooms.Location = new System.Drawing.Point(12, 10);
            this.lblQuickRooms.Name = "lblQuickRooms";
            this.lblQuickRooms.Size = new System.Drawing.Size(50, 17);
            this.lblQuickRooms.TabIndex = 1;
            this.lblQuickRooms.Text = "Rooms";
            // 
            // pnlQuickReservations
            // 
            this.pnlQuickReservations.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(247)))), ((int)(((byte)(246)))));
            this.pnlQuickReservations.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlQuickReservations.Controls.Add(this.lblQuickReservationsNote);
            this.pnlQuickReservations.Controls.Add(this.lblQuickReservations);
            this.pnlQuickReservations.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlQuickReservations.Location = new System.Drawing.Point(259, 0);
            this.pnlQuickReservations.Margin = new System.Windows.Forms.Padding(6, 0, 0, 6);
            this.pnlQuickReservations.Name = "pnlQuickReservations";
            this.pnlQuickReservations.Size = new System.Drawing.Size(247, 58);
            this.pnlQuickReservations.TabIndex = 1;
            // 
            // lblQuickReservationsNote
            // 
            this.lblQuickReservationsNote.AutoSize = true;
            this.lblQuickReservationsNote.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblQuickReservationsNote.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(88)))), ((int)(((byte)(82)))), ((int)(((byte)(84)))));
            this.lblQuickReservationsNote.Location = new System.Drawing.Point(12, 32);
            this.lblQuickReservationsNote.Name = "lblQuickReservationsNote";
            this.lblQuickReservationsNote.Size = new System.Drawing.Size(121, 17);
            this.lblQuickReservationsNote.TabIndex = 2;
            this.lblQuickReservationsNote.Text = "Booking workspace";
            // 
            // lblQuickReservations
            // 
            this.lblQuickReservations.AutoSize = true;
            this.lblQuickReservations.BackColor = System.Drawing.Color.Transparent;
            this.lblQuickReservations.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblQuickReservations.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(31)))), ((int)(((byte)(33)))));
            this.lblQuickReservations.Location = new System.Drawing.Point(12, 10);
            this.lblQuickReservations.Name = "lblQuickReservations";
            this.lblQuickReservations.Size = new System.Drawing.Size(87, 17);
            this.lblQuickReservations.TabIndex = 1;
            this.lblQuickReservations.Text = "Reservations";
            // 
            // pnlQuickAddClient
            // 
            this.pnlQuickAddClient.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(247)))), ((int)(((byte)(246)))));
            this.pnlQuickAddClient.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlQuickAddClient.Controls.Add(this.lblQuickAddClientNote);
            this.pnlQuickAddClient.Controls.Add(this.lblQuickAddClient);
            this.pnlQuickAddClient.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlQuickAddClient.Location = new System.Drawing.Point(0, 0);
            this.pnlQuickAddClient.Margin = new System.Windows.Forms.Padding(0, 0, 6, 6);
            this.pnlQuickAddClient.Name = "pnlQuickAddClient";
            this.pnlQuickAddClient.Size = new System.Drawing.Size(247, 58);
            this.pnlQuickAddClient.TabIndex = 0;
            this.pnlQuickAddClient.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlContent_Paint);
            this.pnlQuickAddClient.MouseClick += new System.Windows.Forms.MouseEventHandler(this.pnlQuickAddClient_MouseClick);
            // 
            // lblQuickAddClientNote
            // 
            this.lblQuickAddClientNote.AutoSize = true;
            this.lblQuickAddClientNote.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblQuickAddClientNote.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(88)))), ((int)(((byte)(82)))), ((int)(((byte)(84)))));
            this.lblQuickAddClientNote.Location = new System.Drawing.Point(12, 32);
            this.lblQuickAddClientNote.Name = "lblQuickAddClientNote";
            this.lblQuickAddClientNote.Size = new System.Drawing.Size(82, 17);
            this.lblQuickAddClientNote.TabIndex = 1;
            this.lblQuickAddClientNote.Text = "Client details";
            // 
            // lblQuickAddClient
            // 
            this.lblQuickAddClient.AutoSize = true;
            this.lblQuickAddClient.BackColor = System.Drawing.Color.Transparent;
            this.lblQuickAddClient.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblQuickAddClient.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(31)))), ((int)(((byte)(33)))));
            this.lblQuickAddClient.Location = new System.Drawing.Point(12, 10);
            this.lblQuickAddClient.Name = "lblQuickAddClient";
            this.lblQuickAddClient.Size = new System.Drawing.Size(71, 17);
            this.lblQuickAddClient.TabIndex = 0;
            this.lblQuickAddClient.Text = "Add client";
            // 
            // lblQuickNote
            // 
            this.lblQuickNote.AutoSize = true;
            this.lblQuickNote.BackColor = System.Drawing.Color.Transparent;
            this.lblQuickNote.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblQuickNote.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(88)))), ((int)(((byte)(82)))), ((int)(((byte)(84)))));
            this.lblQuickNote.Location = new System.Drawing.Point(32, 298);
            this.lblQuickNote.Name = "lblQuickNote";
            this.lblQuickNote.Size = new System.Drawing.Size(159, 15);
            this.lblQuickNote.TabIndex = 4;
            this.lblQuickNote.Text = "Shortcuts to the core screens";
            // 
            // lblQuickTitle
            // 
            this.lblQuickTitle.AutoSize = true;
            this.lblQuickTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblQuickTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblQuickTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(31)))), ((int)(((byte)(33)))));
            this.lblQuickTitle.Location = new System.Drawing.Point(32, 274);
            this.lblQuickTitle.Name = "lblQuickTitle";
            this.lblQuickTitle.Size = new System.Drawing.Size(106, 21);
            this.lblQuickTitle.TabIndex = 3;
            this.lblQuickTitle.Text = "Quick access";
            // 
            // tlpSummary
            // 
            this.tlpSummary.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tlpSummary.ColumnCount = 3;
            this.tlpSummary.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tlpSummary.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tlpSummary.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tlpSummary.Controls.Add(this.pnlReservationsCard, 2, 0);
            this.tlpSummary.Controls.Add(this.pnlRoomCard, 0, 0);
            this.tlpSummary.Controls.Add(this.pnlClientCard, 1, 0);
            this.tlpSummary.Location = new System.Drawing.Point(32, 126);
            this.tlpSummary.Name = "tlpSummary";
            this.tlpSummary.RowCount = 1;
            this.tlpSummary.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpSummary.Size = new System.Drawing.Size(506, 132);
            this.tlpSummary.TabIndex = 2;
            // 
            // pnlReservationsCard
            // 
            this.pnlReservationsCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlReservationsCard.Controls.Add(this.lblReservationsCount);
            this.pnlReservationsCard.Controls.Add(this.lblReservations);
            this.pnlReservationsCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlReservationsCard.Location = new System.Drawing.Point(342, 0);
            this.pnlReservationsCard.Margin = new System.Windows.Forms.Padding(6, 0, 0, 0);
            this.pnlReservationsCard.Name = "pnlReservationsCard";
            this.pnlReservationsCard.Size = new System.Drawing.Size(164, 132);
            this.pnlReservationsCard.TabIndex = 2;
            // 
            // lblReservationsCount
            // 
            this.lblReservationsCount.AutoSize = true;
            this.lblReservationsCount.BackColor = System.Drawing.Color.Transparent;
            this.lblReservationsCount.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblReservationsCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(31)))), ((int)(((byte)(33)))));
            this.lblReservationsCount.Location = new System.Drawing.Point(16, 48);
            this.lblReservationsCount.Margin = new System.Windows.Forms.Padding(6, 0, 0, 0);
            this.lblReservationsCount.Name = "lblReservationsCount";
            this.lblReservationsCount.Size = new System.Drawing.Size(46, 45);
            this.lblReservationsCount.TabIndex = 3;
            this.lblReservationsCount.Text = "--";
            // 
            // lblReservations
            // 
            this.lblReservations.AutoSize = true;
            this.lblReservations.BackColor = System.Drawing.Color.Transparent;
            this.lblReservations.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblReservations.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(88)))), ((int)(((byte)(82)))), ((int)(((byte)(84)))));
            this.lblReservations.Location = new System.Drawing.Point(16, 16);
            this.lblReservations.Name = "lblReservations";
            this.lblReservations.Size = new System.Drawing.Size(82, 17);
            this.lblReservations.TabIndex = 1;
            this.lblReservations.Text = "Reservations";
            // 
            // pnlRoomCard
            // 
            this.pnlRoomCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlRoomCard.Controls.Add(this.lblRoomsCount);
            this.pnlRoomCard.Controls.Add(this.lblRoom);
            this.pnlRoomCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlRoomCard.Location = new System.Drawing.Point(0, 0);
            this.pnlRoomCard.Margin = new System.Windows.Forms.Padding(0, 0, 6, 0);
            this.pnlRoomCard.Name = "pnlRoomCard";
            this.pnlRoomCard.Size = new System.Drawing.Size(162, 132);
            this.pnlRoomCard.TabIndex = 0;
            // 
            // lblRoomsCount
            // 
            this.lblRoomsCount.AutoSize = true;
            this.lblRoomsCount.BackColor = System.Drawing.Color.Transparent;
            this.lblRoomsCount.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRoomsCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(31)))), ((int)(((byte)(33)))));
            this.lblRoomsCount.Location = new System.Drawing.Point(16, 48);
            this.lblRoomsCount.Name = "lblRoomsCount";
            this.lblRoomsCount.Size = new System.Drawing.Size(46, 45);
            this.lblRoomsCount.TabIndex = 1;
            this.lblRoomsCount.Text = "--";
            // 
            // lblRoom
            // 
            this.lblRoom.AutoSize = true;
            this.lblRoom.BackColor = System.Drawing.Color.Transparent;
            this.lblRoom.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRoom.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(88)))), ((int)(((byte)(82)))), ((int)(((byte)(84)))));
            this.lblRoom.Location = new System.Drawing.Point(16, 16);
            this.lblRoom.Name = "lblRoom";
            this.lblRoom.Size = new System.Drawing.Size(49, 17);
            this.lblRoom.TabIndex = 0;
            this.lblRoom.Text = "Rooms";
            // 
            // pnlClientCard
            // 
            this.pnlClientCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlClientCard.Controls.Add(this.lblClientsCount);
            this.pnlClientCard.Controls.Add(this.lblClients);
            this.pnlClientCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlClientCard.Location = new System.Drawing.Point(174, 0);
            this.pnlClientCard.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.pnlClientCard.Name = "pnlClientCard";
            this.pnlClientCard.Size = new System.Drawing.Size(156, 132);
            this.pnlClientCard.TabIndex = 1;
            // 
            // lblClientsCount
            // 
            this.lblClientsCount.AutoSize = true;
            this.lblClientsCount.BackColor = System.Drawing.Color.Transparent;
            this.lblClientsCount.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblClientsCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(31)))), ((int)(((byte)(33)))));
            this.lblClientsCount.Location = new System.Drawing.Point(16, 48);
            this.lblClientsCount.Name = "lblClientsCount";
            this.lblClientsCount.Size = new System.Drawing.Size(46, 45);
            this.lblClientsCount.TabIndex = 2;
            this.lblClientsCount.Text = "--";
            // 
            // lblClients
            // 
            this.lblClients.AutoSize = true;
            this.lblClients.BackColor = System.Drawing.Color.Transparent;
            this.lblClients.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblClients.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(88)))), ((int)(((byte)(82)))), ((int)(((byte)(84)))));
            this.lblClients.Location = new System.Drawing.Point(16, 16);
            this.lblClients.Margin = new System.Windows.Forms.Padding(0, 0, 3, 0);
            this.lblClients.Name = "lblClients";
            this.lblClients.Size = new System.Drawing.Size(46, 17);
            this.lblClients.TabIndex = 1;
            this.lblClients.Text = "Clients";
            // 
            // lblPageSubtitle
            // 
            this.lblPageSubtitle.AutoSize = true;
            this.lblPageSubtitle.BackColor = System.Drawing.Color.Transparent;
            this.lblPageSubtitle.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPageSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(88)))), ((int)(((byte)(82)))), ((int)(((byte)(84)))));
            this.lblPageSubtitle.Location = new System.Drawing.Point(32, 78);
            this.lblPageSubtitle.Name = "lblPageSubtitle";
            this.lblPageSubtitle.Size = new System.Drawing.Size(138, 17);
            this.lblPageSubtitle.TabIndex = 1;
            this.lblPageSubtitle.Text = "Your hotel, at a glance";
            // 
            // lblPageTitle
            // 
            this.lblPageTitle.AutoSize = true;
            this.lblPageTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblPageTitle.Font = new System.Drawing.Font("Segoe UI", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPageTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(31)))), ((int)(((byte)(33)))));
            this.lblPageTitle.Location = new System.Drawing.Point(32, 28);
            this.lblPageTitle.Name = "lblPageTitle";
            this.lblPageTitle.Size = new System.Drawing.Size(147, 40);
            this.lblPageTitle.TabIndex = 0;
            this.lblPageTitle.Text = "Overview";
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(800, 645);
            this.Controls.Add(this.pnlContent);
            this.Controls.Add(this.pnlSidebar);
            this.ForeColor = System.Drawing.Color.Black;
            this.Location = new System.Drawing.Point(20, 25);
            this.Name = "MainForm";
            this.Text = "Hotel Management";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.pnlSidebar.ResumeLayout(false);
            this.pnlContent.ResumeLayout(false);
            this.pnlContent.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRecentReservations)).EndInit();
            this.tlpQuickAccess.ResumeLayout(false);
            this.pnlQuickStaff.ResumeLayout(false);
            this.pnlQuickStaff.PerformLayout();
            this.pnlQuickRooms.ResumeLayout(false);
            this.pnlQuickRooms.PerformLayout();
            this.pnlQuickReservations.ResumeLayout(false);
            this.pnlQuickReservations.PerformLayout();
            this.pnlQuickAddClient.ResumeLayout(false);
            this.pnlQuickAddClient.PerformLayout();
            this.tlpSummary.ResumeLayout(false);
            this.pnlReservationsCard.ResumeLayout(false);
            this.pnlReservationsCard.PerformLayout();
            this.pnlRoomCard.ResumeLayout(false);
            this.pnlRoomCard.PerformLayout();
            this.pnlClientCard.ResumeLayout(false);
            this.pnlClientCard.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.Label lblHotelTitle;
        private System.Windows.Forms.Button btnOverview;
        private System.Windows.Forms.Button btnStaff;
        private System.Windows.Forms.Button btnRooms;
        private System.Windows.Forms.Button btnReservations;
        private System.Windows.Forms.Button btnClients;
        private System.Windows.Forms.Panel pnlContent;
        private System.Windows.Forms.Label lblPageTitle;
        private System.Windows.Forms.Label lblPageSubtitle;
        private System.Windows.Forms.TableLayoutPanel tlpSummary;
        private System.Windows.Forms.Panel pnlReservationsCard;
        private System.Windows.Forms.Panel pnlRoomCard;
        private System.Windows.Forms.Panel pnlClientCard;
        private System.Windows.Forms.Label lblRoom;
        private System.Windows.Forms.Label lblReservations;
        private System.Windows.Forms.Label lblClients;
        private System.Windows.Forms.Label lblRoomsCount;
        private System.Windows.Forms.Label lblReservationsCount;
        private System.Windows.Forms.Label lblClientsCount;
        private System.Windows.Forms.Label lblQuickNote;
        private System.Windows.Forms.Label lblQuickTitle;
        private System.Windows.Forms.TableLayoutPanel tlpQuickAccess;
        private System.Windows.Forms.Panel pnlQuickReservations;
        private System.Windows.Forms.Panel pnlQuickAddClient;
        private System.Windows.Forms.Panel pnlQuickRooms;
        private System.Windows.Forms.Panel pnlQuickStaff;
        private System.Windows.Forms.Label lblQuickStaff;
        private System.Windows.Forms.Label lblQuickRooms;
        private System.Windows.Forms.Label lblQuickReservations;
        private System.Windows.Forms.Label lblQuickAddClient;
        private System.Windows.Forms.Label lblQuickRoomsNote;
        private System.Windows.Forms.Label lblQuickReservationsNote;
        private System.Windows.Forms.Label lblQuickAddClientNote;
        private System.Windows.Forms.Label lblQuickStaffNote;
        private System.Windows.Forms.DataGridView dgvRecentReservations;
        private System.Windows.Forms.Label lblRecentTitle;
        private System.Windows.Forms.DataGridViewTextBoxColumn colReservation;
        private System.Windows.Forms.DataGridViewTextBoxColumn colClient;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRoom;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDates;
    }
}