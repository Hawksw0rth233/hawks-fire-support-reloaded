using System;
using System.Reflection;
using Comfort.Common;
using EFT;
using EFT.Ballistics;
using EFT.InventoryLogic;
using UnityEngine;

namespace SamSWAT.FireSupport.Utils
{
    internal static class WeaponClass
    {
        private static BallisticsCalculator _ballisticsCalc;
        private static Player _player;
        private static Weapon _weapon;
        public static void Init()
        {
            var world = Singleton<GameWorld>.Instance;
            _player = world.MainPlayer;
            _ballisticsCalc = (BallisticsCalculator)world.SharedBallisticsCalculator;
            _weapon = (Weapon)Singleton<EFT.ItemFactory>.Instance.CreateItem(MongoID.Generate(), "660b2d05cec10101410e7d7b", null);
        }

        public static void FireProjectile(object ammo, Vector3 shotPosition, Vector3 shotDirection, float speedFactor)
        {
            if (ammo == null)
                ammo = GetAmmo("660b2d05cec10101410e7d7a");
            var shot = _ballisticsCalc.CreateShot((Ammo)ammo, shotPosition, shotDirection,
                0, _player.ProfileId, _weapon, speedFactor, 0);
            _ballisticsCalc.Shoot(shot);
        }

        public static object GetAmmo(string tid)
        {
            return Singleton<EFT.ItemFactory>.Instance.CreateItem(MongoID.Generate(), tid, null);
        }
    }
}
