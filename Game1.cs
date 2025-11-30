using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using SharpDX.DirectWrite;
using SharpDX.MediaFoundation;
using System.Collections.Generic;
using System;


namespace Test_Collision_Rectangles
{
    public class Game1 : Game
    {
        private GraphicsDeviceManager graphics;
        private SpriteBatch spriteBatch;
        public Player player;
        public Platform platform;
        public SpriteFont spriteFont;

        public bool collideLeft;
        public bool collideRight;
        public bool collideTop;
        public bool collideBot;
        public bool collided;

        public string collTop;
        public string collBot;
        public string collRigt;
        public string collLeft;


        public Vector2 shortestVector;



        public Game1()
        {
            graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;
        }

        protected override void Initialize()
        {
            // TODO: Add your initialization logic here

            base.Initialize();
        }

        protected override void LoadContent()
        {
            spriteBatch = new SpriteBatch(GraphicsDevice);
            AssetManager.LoadTextures(Content);
            player = new Player(new Rectangle(50, 0, 50, 50), Vector2.Zero, AssetManager.rectangleTex);
            platform = new Platform(new Rectangle(300, 300, 50, 50), Vector2.Zero, AssetManager.rectangleTex);
            spriteFont = Content.Load<SpriteFont>("SpriteFont");
            shortestVector = Vector2.Zero;


            // TODO: use this.Content to load your game content here
        }
        // Returns the shortest Vector to be used later on when updating the new position.
        public void SetShortestVector(Vector2 u, Vector2 d, Vector2 r, Vector2 l)
        {

            if (collideBot)
            {
                d.Y *= 0.95f;
                shortestVector = d;
            }
            else if (collideTop)
            {
                u.Y *= 0.95f;
                shortestVector = u;
            }
            else if (collideLeft)
            {
                l.X *= 0.95f;
                shortestVector = l;
            }
            else if (collideRight)
            {
                r.X *= 0.95f;
                shortestVector = r;
            }



        }


        public void UpdatePlayerCollision(Vector2 newPositionVector)
        {
            if (collided)
            {
                player.setPlayerPosition(newPositionVector);
            }


        }

        public void ResetCollidedBools()
        {
            collided = false;
            collideBot = false;
            collideLeft = false;
            collideRight = false;
            collideTop = false;
        }

        // Calculates the new Vectors from the 2 colliding rectangles, 
        // Also sets the boolan logic, 
        public void CheckCollision(Rectangle playerBox, Rectangle platformBox)
        {
            if (!playerBox.Intersects(platformBox))
                return;
            else if (playerBox.Intersects(platformBox))
            {
              
                shortestVector = Vector2.Zero;
                collided = true;
                Vector2 u = new Vector2(0, platformBox.Top - playerBox.Bottom); // Up Vector
                Vector2 l = new Vector2(platformBox.Left - playerBox.Right, 0); // Left Vector
                Vector2 r = new Vector2(platformBox.Right - playerBox.Left, 0); // Right Vector
                Vector2 d = new Vector2(0, platformBox.Bottom - playerBox.Top); // Down Vector'
                float u_Length = u.X * u.X + u.Y * u.Y;
                float l_Length = l.X * l.X + l.Y * l.Y;
                float r_Length = r.X * r.X + r.Y * r.Y;
                float d_Length = d.X * d.X + d.Y * d.Y;
                float verticalMin = Math.Min(u_Length, d_Length);
                float horizontalMin = Math.Min(l_Length, r_Length);

                if(verticalMin < horizontalMin)
                {
                    if (u_Length < d_Length)
                        collideTop = true;
                    else collideBot = true;
                }
                else
                {
                    if(l_Length < r_Length)
                    {
                        collideLeft = true;
                    }
                    else
                    {
                        collideRight = true;
                    }
                }
                    SetShortestVector(u, d, r, l); // Needs to be here to update the new vector.
            }

        }

  
        protected override void Update(GameTime gameTime)
        {
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();
            KeyMouseReader.Update();
            // TODO: Add your update logic here
            player.Update(gameTime);
            CheckCollision(player.Rectangle, platform.Rectangle);
            UpdatePlayerCollision(shortestVector);
            ResetCollidedBools();


            platform.Update(gameTime);
            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.CornflowerBlue);
            spriteBatch.Begin();

            player.Draw(spriteBatch);
            platform.Draw(spriteBatch);

            spriteBatch.End();
            // TODO: Add your drawing code here

            base.Draw(gameTime);
        }
    }
}
