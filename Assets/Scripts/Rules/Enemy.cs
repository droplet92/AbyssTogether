using System;
using System.Collections.Generic;
using System.Linq;
using AbyssTogether.Keys;

namespace AbyssTogether.Rules
{
    public class Enemy
    {
        public Enemy(Combatant combatant, IEnumerable<EnemyActionKey> actions)
        {
            Combatant = combatant;
            this.actions = actions.ToList();
            if (this.actions.Count == 0)
                throw new ArgumentException("An enemy needs at least one action.", nameof(actions));
        }

        public Combatant Combatant { get; }
        public EnemyActionKey NextAction => actions[0];

        public EnemyActionKey TakeAction()
        {
            var current = actions[0];
            actions.RemoveAt(0);
            actions.Add(current);
            return current;
        }

        private readonly List<EnemyActionKey> actions;
    }
}
