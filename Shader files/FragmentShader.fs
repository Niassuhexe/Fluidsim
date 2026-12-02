#version 430

in vec2 TexCoord;

out vec4 FragColor;

uniform sampler2D myTexture;

void main()
{
    vec2 cellData = texture(myTexture, TexCoord).rg;
    FragColor = vec4(cellData.x, cellData.y, 0.0, 1.0);
}
