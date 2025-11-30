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
    public class Player
    {
        private Rectangle rectangle;
        public Vector2 position;
        public Texture2D texture;
        public Rectangle Rectangle { get { return rectangle; } }
        public Player(Rectangle rectangle, Vector2 position, Texture2D texture)
        {
            this.rectangle = rectangle;
            this.position = position;
            this.texture = AssetManager.rectangleTex;
        }


        public void Update(GameTime gameTime)
        {
            if(KeyMouseReader.keyState.IsKeyDown(Keys.A))
            {
                position.X -= 3;
            }
            if (KeyMouseReader.keyState.IsKeyDown(Keys.D))
            {
                position.X += 3;
            }
            if (KeyMouseReader.keyState.IsKeyDown(Keys.W))
            {
                position.Y -= 3;
            }
            if (KeyMouseReader.keyState.IsKeyDown(Keys.S))
            {
                position.Y += 3;
            }
            


            rectangle.X = (int)position.X;
            rectangle.Y = (int)position.Y;
        }

        public void setPlayerPosition(Vector2 updateVector)
        {
            position.X += (int)updateVector.X;
            position.Y += (int)updateVector.Y;


        }

        public void Draw(SpriteBatch spriteBatch)
        {
            spriteBatch.Draw(texture, rectangle, Color.White);
        }


    }
}
