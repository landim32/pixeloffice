using PixelOffice.Core.Office;
using PixelOffice.Settings;

namespace PixelOffice.Tests;

public class CharacterFormTests
{
    [Fact]
    public void Opens_with_the_current_character_selected()
    {
        for (var character = 0; character < Agent.CharacterCount; character++)
        {
            using var form = new CharacterForm("agente", character, dpi: 96);
            Assert.Equal(character, form.Character);
        }
    }
}
