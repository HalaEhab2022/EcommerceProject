using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ECommerce.Migrations
{
    /// <inheritdoc />
    public partial class AddDataToHalaModel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("insert into Halas (Name, Description, Status) values ('Mobiles', 'Maecenas tincidunt lacus at" +
                " velit.', 1);insert into Halas (Name, Description, Status) values ('Computers', 'In hac habitasse platea" +
                " dictumst. Aliquam augue quam, sollicitudin vitae, consectetuer eget, rutrum at, lorem. Integer tincidunt ante vel" +
                " ipsum.', 0);insert into Halas (Name, Description, Status) values ('Laptops', 'Sed sagittis. Nam congue," +
                " risus semper porta volutpat, quam pede lobortis ligula, sit amet eleifend pede libero quis orci. Nullam molestie nibh" +
                " in lectus. Pellentesque at nulla. Suspendisse potenti. Cras in purus eu magna vulputate luctus. Cum sociis natoque" +
                " penatibus et magnis dis parturient montes, nascetur ridiculus mus. Vivamus vestibulum sagittis sapien. Cum sociis" +
                " natoque penatibus et magnis dis parturient montes, nascetur ridiculus mus. Etiam vel augue.', 0);insert into" +
                " Halas (Name, Description, Status) values ('Cameras', 'Proin eu mi. Nulla ac enim. In tempor, turpis nec" +
                " euismod scelerisque, quam turpis adipiscing lorem, vitae mattis nibh ligula nec sem.', 1);insert into Halas" +
                " (Name, Description, Status) values ('Accessories', 'Nullam orci pede, venenatis non, sodales sed, tincidunt eu," +
                " felis. Fusce posuere felis sed lacus. Morbi sem mauris, laoreet ut, rhoncus aliquet, pulvinar sed, nisl. Nunc rhoncus" +
                " dui vel sem. Sed sagittis.', 1);");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("TRUNCATE TABLE Halas");
        }
    }
}
