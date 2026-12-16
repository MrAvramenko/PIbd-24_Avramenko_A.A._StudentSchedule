namespace StudentSchedule.Forms
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer? components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            menuStripMain = new MenuStrip();
            directoriesToolStripMenuItem = new ToolStripMenuItem();
            classroomsToolStripMenuItem = new ToolStripMenuItem();
            studentGroupsToolStripMenuItem = new ToolStripMenuItem();
            teachersToolStripMenuItem = new ToolStripMenuItem();
            operationsToolStripMenuItem = new ToolStripMenuItem();
            curriculumEntriesToolStripMenuItem = new ToolStripMenuItem();
            teachingAssignmentsToolStripMenuItem = new ToolStripMenuItem();
            scheduledLessonsToolStripMenuItem = new ToolStripMenuItem();
            reportsToolStripMenuItem = new ToolStripMenuItem();
            directoryReportToolStripMenuItem = new ToolStripMenuItem();
            teacherReportToolStripMenuItem = new ToolStripMenuItem();
            lessonChartReportToolStripMenuItem = new ToolStripMenuItem();
            menuStripMain.SuspendLayout();
            SuspendLayout();
            // 
            // menuStripMain
            // 
            menuStripMain.Items.AddRange(new ToolStripItem[] { directoriesToolStripMenuItem, operationsToolStripMenuItem, reportsToolStripMenuItem });
            menuStripMain.Location = new Point(0, 0);
            menuStripMain.Name = "menuStripMain";
            menuStripMain.Size = new Size(884, 24);
            menuStripMain.TabIndex = 0;
            // 
            // directoriesToolStripMenuItem
            // 
            directoriesToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { classroomsToolStripMenuItem, studentGroupsToolStripMenuItem, teachersToolStripMenuItem });
            directoriesToolStripMenuItem.Name = "directoriesToolStripMenuItem";
            directoriesToolStripMenuItem.Size = new Size(94, 20);
            directoriesToolStripMenuItem.Text = "Справочники";
            // 
            // classroomsToolStripMenuItem
            // 
            classroomsToolStripMenuItem.Name = "classroomsToolStripMenuItem";
            classroomsToolStripMenuItem.Size = new Size(173, 22);
            classroomsToolStripMenuItem.Text = "Аудитории";
            classroomsToolStripMenuItem.Click += ClassroomsToolStripMenuItem_Click;
            // 
            // studentGroupsToolStripMenuItem
            // 
            studentGroupsToolStripMenuItem.Name = "studentGroupsToolStripMenuItem";
            studentGroupsToolStripMenuItem.Size = new Size(173, 22);
            studentGroupsToolStripMenuItem.Text = "Группы студентов";
            studentGroupsToolStripMenuItem.Click += StudentGroupsToolStripMenuItem_Click;
            // 
            // teachersToolStripMenuItem
            // 
            teachersToolStripMenuItem.Name = "teachersToolStripMenuItem";
            teachersToolStripMenuItem.Size = new Size(173, 22);
            teachersToolStripMenuItem.Text = "Преподаватели";
            teachersToolStripMenuItem.Click += TeachersToolStripMenuItem_Click;
            // 
            // operationsToolStripMenuItem
            // 
            operationsToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { curriculumEntriesToolStripMenuItem, teachingAssignmentsToolStripMenuItem, scheduledLessonsToolStripMenuItem });
            operationsToolStripMenuItem.Name = "operationsToolStripMenuItem";
            operationsToolStripMenuItem.Size = new Size(75, 20);
            operationsToolStripMenuItem.Text = "Операции";
            // 
            // curriculumEntriesToolStripMenuItem
            // 
            curriculumEntriesToolStripMenuItem.Name = "curriculumEntriesToolStripMenuItem";
            curriculumEntriesToolStripMenuItem.Size = new Size(204, 22);
            curriculumEntriesToolStripMenuItem.Text = "Учебный план";
            curriculumEntriesToolStripMenuItem.Click += CurriculumEntriesToolStripMenuItem_Click;
            // 
            // teachingAssignmentsToolStripMenuItem
            // 
            teachingAssignmentsToolStripMenuItem.Name = "teachingAssignmentsToolStripMenuItem";
            teachingAssignmentsToolStripMenuItem.Size = new Size(204, 22);
            teachingAssignmentsToolStripMenuItem.Text = "Назначение дисциплин";
            teachingAssignmentsToolStripMenuItem.Click += TeachingAssignmentsToolStripMenuItem_Click;
            // 
            // scheduledLessonsToolStripMenuItem
            // 
            scheduledLessonsToolStripMenuItem.Name = "scheduledLessonsToolStripMenuItem";
            scheduledLessonsToolStripMenuItem.Size = new Size(204, 22);
            scheduledLessonsToolStripMenuItem.Text = "Расписание";
            scheduledLessonsToolStripMenuItem.Click += ScheduledLessonsToolStripMenuItem_Click;
            // 
            // reportsToolStripMenuItem
            // 
            reportsToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { directoryReportToolStripMenuItem, teacherReportToolStripMenuItem, lessonChartReportToolStripMenuItem });
            reportsToolStripMenuItem.Name = "reportsToolStripMenuItem";
            reportsToolStripMenuItem.Size = new Size(60, 20);
            reportsToolStripMenuItem.Text = "Отчеты";
            // 
            // directoryReportToolStripMenuItem
            // 
            directoryReportToolStripMenuItem.Name = "directoryReportToolStripMenuItem";
            directoryReportToolStripMenuItem.Size = new Size(254, 22);
            directoryReportToolStripMenuItem.Text = "Справочники в Word";
            directoryReportToolStripMenuItem.Click += DirectoryReportToolStripMenuItem_Click;
            // 
            // teacherReportToolStripMenuItem
            // 
            teacherReportToolStripMenuItem.Name = "teacherReportToolStripMenuItem";
            teacherReportToolStripMenuItem.Size = new Size(254, 22);
            teacherReportToolStripMenuItem.Text = "Операции преподавателя в Excel";
            teacherReportToolStripMenuItem.Click += TeacherReportToolStripMenuItem_Click;
            // 
            // lessonChartReportToolStripMenuItem
            // 
            lessonChartReportToolStripMenuItem.Name = "lessonChartReportToolStripMenuItem";
            lessonChartReportToolStripMenuItem.Size = new Size(254, 22);
            lessonChartReportToolStripMenuItem.Text = "Диаграмма занятий в PDF";
            lessonChartReportToolStripMenuItem.Click += LessonChartReportToolStripMenuItem_Click;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(884, 561);
            Controls.Add(menuStripMain);
            MainMenuStrip = menuStripMain;
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Составление расписания";
            menuStripMain.ResumeLayout(false);
            menuStripMain.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStripMain;
        private ToolStripMenuItem directoriesToolStripMenuItem;
        private ToolStripMenuItem classroomsToolStripMenuItem;
        private ToolStripMenuItem studentGroupsToolStripMenuItem;
        private ToolStripMenuItem teachersToolStripMenuItem;
        private ToolStripMenuItem operationsToolStripMenuItem;
        private ToolStripMenuItem curriculumEntriesToolStripMenuItem;
        private ToolStripMenuItem teachingAssignmentsToolStripMenuItem;
        private ToolStripMenuItem scheduledLessonsToolStripMenuItem;
        private ToolStripMenuItem reportsToolStripMenuItem;
        private ToolStripMenuItem directoryReportToolStripMenuItem;
        private ToolStripMenuItem teacherReportToolStripMenuItem;
        private ToolStripMenuItem lessonChartReportToolStripMenuItem;
    }
}