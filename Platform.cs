using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;


namespace Test_Collision_Rectangles
{
    public class Platform
    {
        private Rectangle rectangle;
        public Vector2 position;
        public Texture2D texture;
        public Rectangle Rectangle { get { return rectangle; } }
        public Platform(Rectangle rectangle, Vector2 position, Texture2D texture)
        {
            this.rectangle = rectangle;
            this.position = position;
            this.texture = AssetManager.rectangleTex;
        } 

        public void Update(GameTime gameTime)
        {

        }

        public void Draw(SpriteBatch spriteBatch)
        {
            spriteBatch.Draw(texture, rectangle, Color.White);
        }


    }
}
