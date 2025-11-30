using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Test_Collision_Rectangles
{
    public class AssetManager
    {

        public static Texture2D rectangleTex;
       


        public static void LoadTextures(ContentManager content)
        {
            rectangleTex = content.Load<Texture2D>("MapEditorTex");
        
        }

    }
}