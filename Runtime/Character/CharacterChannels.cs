using UnityEngine;

namespace Infohazard.ControlSystem {
    public class CharacterChannels : Channels {
        private Vector3 _movement;

        public Vector3 Movement {
            get => _movement;
            set => _movement = value.sqrMagnitude > 1f ? value.normalized * 1f : value;
        }

        public Quaternion Rotation { get; set; }

        public bool Jump { get; set; }


        public override void ClearInput() {
            base.ClearInput();
            _movement = new Vector3(0f, 0f, 0f);
        }
    }
}
