using System;
using System.Collections.Generic;
using System.Linq;
using AbyssTogether.Keys;

namespace AbyssTogether.Rules
{
    public class EnemyTeam
    {
        public EnemyTeam(IEnumerable<Enemy> enemies) => this.enemies = enemies.ToList();

        public int Count => enemies.Count;
        public Enemy this[int index] => enemies[index];
        public bool AreAllDown => enemies.All(enemy => enemy.Combatant.IsDead);

        public MemberKey? PickTarget(Func<MemberKey, bool> isDown, Func<int, int, int> randomRange)
        {
            var alive = TargetOrder
                .Where(member => !isDown(member))
                .ToList();
            if (alive.Count == 0) return null;
            return alive[randomRange(0, alive.Count)];
        }

        private static readonly MemberKey[] TargetOrder = { MemberKey.Healer, MemberKey.Magician, MemberKey.Swordsman, MemberKey.Warrior };

        private readonly List<Enemy> enemies;
    }
}
