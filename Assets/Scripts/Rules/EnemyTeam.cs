using System;
using System.Collections.Generic;
using System.Linq;
using AbyssTogether.Keys;

namespace AbyssTogether.Rules
{
    public class Enemy
    {
        private readonly List<EnemyActionKey> actions;

        public Combatant Combatant { get; }
        public EnemyActionKey NextAction => actions[0];

        public Enemy(Combatant combatant, IEnumerable<EnemyActionKey> actions)
        {
            Combatant = combatant;
            this.actions = actions.ToList();
            if (this.actions.Count == 0)
                throw new ArgumentException("An enemy needs at least one action.", nameof(actions));
        }

        public EnemyActionKey TakeAction()
        {
            var current = actions[0];
            actions.RemoveAt(0);
            actions.Add(current);
            return current;
        }
    }

    public class EnemyTeam
    {
        private static readonly MemberKey[] TargetOrder = { MemberKey.Healer, MemberKey.Magician, MemberKey.Swordsman, MemberKey.Warrior };

        private readonly List<Enemy> enemies;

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
    }
}
