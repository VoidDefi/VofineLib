using ReLogic.Content;
using System;
using Terraria.ModLoader;

namespace VofineLib.Utilities
{
    /// <summary>
    /// Stores and automatically loads an asset upon the first attempt to access the resource. 
    /// It is recommended to use this EXCLUSIVELY as a class field, preferably with the <c>readonly</c> modifier.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class AutoAsset<T> where T : class 
    {
        public string Name { get; }

        public AssetRequestMode RequestMode { get; }

        private Asset<T> asset;

        public Asset<T> Asset
        {
            get
            {
                if (asset == null)
                    asset = ModContent.Request<T>(Name, RequestMode);

                return asset;
            }
        }

        public T Value => Asset.Value;

        public AutoAsset(string name, AssetRequestMode requestMode = AssetRequestMode.AsyncLoad)
        {
            if (name == null) 
                throw new ArgumentNullException("name");

            Name = name;
            RequestMode = requestMode;
        }
    }
}
