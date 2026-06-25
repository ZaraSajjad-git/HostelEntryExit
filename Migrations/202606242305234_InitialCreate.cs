namespace WindowsFormsApp1HostelEntryExitSystem.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class InitialCreate : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.EntryRecords",
                c => new
                    {
                        EntryId = c.Int(nullable: false, identity: true),
                        StudentId = c.Int(nullable: false),
                        EntryDateTime = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.EntryId)
                .ForeignKey("dbo.Students", t => t.StudentId, cascadeDelete: true)
                .Index(t => t.StudentId);
            
            CreateTable(
                "dbo.Students",
                c => new
                    {
                        StudentId = c.Int(nullable: false, identity: true),
                        RegistrationNo = c.String(nullable: false),
                        StudentName = c.String(nullable: false),
                        Department = c.String(nullable: false),
                        RoomNo = c.String(nullable: false),
                        PhoneNo = c.String(nullable: false),
                        Status = c.String(),
                    })
                .PrimaryKey(t => t.StudentId);
            
            CreateTable(
                "dbo.ExitRecords",
                c => new
                    {
                        ExitId = c.Int(nullable: false, identity: true),
                        StudentId = c.Int(nullable: false),
                        ExitDateTime = c.DateTime(nullable: false),
                        Reason = c.String(nullable: false),
                        ExpectedReturn = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.ExitId)
                .ForeignKey("dbo.Students", t => t.StudentId, cascadeDelete: true)
                .Index(t => t.StudentId);
            
            CreateTable(
                "dbo.Users",
                c => new
                    {
                        UserId = c.Int(nullable: false, identity: true),
                        Username = c.String(nullable: false),
                        Password = c.String(nullable: false),
                    })
                .PrimaryKey(t => t.UserId);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.ExitRecords", "StudentId", "dbo.Students");
            DropForeignKey("dbo.EntryRecords", "StudentId", "dbo.Students");
            DropIndex("dbo.ExitRecords", new[] { "StudentId" });
            DropIndex("dbo.EntryRecords", new[] { "StudentId" });
            DropTable("dbo.Users");
            DropTable("dbo.ExitRecords");
            DropTable("dbo.Students");
            DropTable("dbo.EntryRecords");
        }
    }
}
