using UnityEngine;
using ThunderRoad;

namespace HemaAI
{
    public class PlayerStateTracker
    {
        public Creature Player { get; private set; }

        // Velocity state
        public float RightHandSpeed { get; private set; }
        public float LeftHandSpeed { get; private set; }
        public float MaxHandSpeed => Mathf.Max(RightHandSpeed, LeftHandSpeed);

        // Swing detection
        public bool IsPlayerSwinging { get; private set; }
        public bool IsPlayerInRecovery { get; private set; }
        public float RecoveryStartTime { get; private set; }

        private bool _wasSwinging;

        // Habit tracking
        public enum AttackZone { HighLeft, HighRight, LowLeft, LowRight, Thrust }

        private const int HABIT_BUFFER_SIZE = 10;
        private readonly AttackZone[] _attackBuffer = new AttackZone[HABIT_BUFFER_SIZE];
        private int _attackBufferIndex;
        public int AttackCount { get; private set; }
        private bool _attackRegistered;

        public float[] ZoneWeights { get; private set; } = new float[5];
        public AttackZone MostCommonZone { get; private set; }

        // Zone of the single most recent attack (as opposed to the rolling ZoneWeights
        // average) - this is the hook a future pose-correctness check would compare
        // against HemaTrainingHud.CurrentMove.targetZone right after a swing completes.
        public AttackZone LastAttackZone { get; private set; }
        public float LastAttackTime { get; private set; }

        public void SetPlayer(Creature player)
        {
            Player = player;
        }

        public void Update(float swingThreshold)
        {
            if (Player == null) return;
            if (Player.isKilled) return;

            ReadVelocities();
            UpdateSwingState(swingThreshold);
            UpdateHabitTracker(swingThreshold);
        }

        private void ReadVelocities()
        {
            // BUG FIX: subtract body locomotion velocity from hand velocity.
            // Without this, walking forward at 2m/s registers as a 2m/s "swing".
            // locomotion.velocity confirmed: Locomotion.cs:111
            Vector3 bodyVelocity = Vector3.zero;
            if (Player.locomotion != null)
                bodyVelocity = Player.locomotion.velocity;

            if (Player.handRight != null && Player.handRight.physicBody != null)
            {
                Vector3 relativeVel = Player.handRight.physicBody.velocity - bodyVelocity;
                RightHandSpeed = relativeVel.magnitude;
            }
            else
                RightHandSpeed = 0f;

            if (Player.handLeft != null && Player.handLeft.physicBody != null)
            {
                Vector3 relativeVel = Player.handLeft.physicBody.velocity - bodyVelocity;
                LeftHandSpeed = relativeVel.magnitude;
            }
            else
                LeftHandSpeed = 0f;
        }

        private void UpdateSwingState(float swingThreshold)
        {
            _wasSwinging = IsPlayerSwinging;
            IsPlayerSwinging = MaxHandSpeed > swingThreshold;

            if (_wasSwinging && !IsPlayerSwinging)
            {
                IsPlayerInRecovery = true;
                RecoveryStartTime = Time.time;
            }

            if (IsPlayerInRecovery && Time.time - RecoveryStartTime > 0.6f)
            {
                IsPlayerInRecovery = false;
            }
        }

        private void UpdateHabitTracker(float swingThreshold)
        {
            if (IsPlayerSwinging && !_attackRegistered)
            {
                _attackRegistered = true;

                // Use the faster hand's velocity for direction classification
                bool rightHand = RightHandSpeed >= LeftHandSpeed;

                // Get velocity relative to body movement
                Vector3 bodyVelocity = Player.locomotion != null
                    ? Player.locomotion.velocity : Vector3.zero;
                Vector3 handVelocity = rightHand
                    ? Player.handRight.physicBody.velocity - bodyVelocity
                    : Player.handLeft.physicBody.velocity - bodyVelocity;

                AttackZone zone = ClassifyAttackZone(handVelocity, Player.transform);
                Debug.Log($"[HemaAI][Zone][CHECKPOINT] Attack recorded: zone={zone}, handSpeed={MaxHandSpeed:F2}, worldVel={handVelocity}");
                RecordAttack(zone);
            }

            if (!IsPlayerSwinging)
                _attackRegistered = false;
        }

        private AttackZone ClassifyAttackZone(Vector3 worldVelocity, Transform playerTransform)
        {
            // Convert to player-local space for consistent left/right
            Vector3 localVel = playerTransform.InverseTransformDirection(worldVelocity);
            Debug.Log($"[HemaAI][Zone][CHECKPOINT] localVel x={localVel.x:F2} y={localVel.y:F2} z={localVel.z:F2} (thrust needs |z| > |x| AND |z| > |y| AND z > 0)");

            // From KCD: 5 slashes + 1 thrust = 6 zones.
            // We use 5 (4 diagonal + thrust) for the ring buffer.

            // Thrust: forward component dominates
            if (Mathf.Abs(localVel.z) > Mathf.Abs(localVel.x) &&
                Mathf.Abs(localVel.z) > Mathf.Abs(localVel.y) &&
                localVel.z > 0)
            {
                return AttackZone.Thrust;
            }

            // Downward velocity = sword descending = high attack (Oberhau)
            // Upward velocity = sword rising = low attack (Unterhau)
            bool isHigh = localVel.y <= 0;
            bool isRight = localVel.x >= 0;

            if (isHigh && isRight)  return AttackZone.HighRight;
            if (isHigh && !isRight) return AttackZone.HighLeft;
            if (!isHigh && isRight) return AttackZone.LowRight;
            return AttackZone.LowLeft;
        }

        private void RecordAttack(AttackZone zone)
        {
            LastAttackZone = zone;
            LastAttackTime = Time.time;

            _attackBuffer[_attackBufferIndex] = zone;
            _attackBufferIndex = (_attackBufferIndex + 1) % HABIT_BUFFER_SIZE;
            if (AttackCount < HABIT_BUFFER_SIZE) AttackCount++;

            RecalculateWeights();
        }

        private void RecalculateWeights()
        {
            int[] counts = new int[5];
            for (int i = 0; i < AttackCount; i++)
                counts[(int)_attackBuffer[i]]++;

            float maxWeight = 0f;
            int maxIndex = 0;
            for (int i = 0; i < 5; i++)
            {
                ZoneWeights[i] = AttackCount > 0 ? (float)counts[i] / AttackCount : 0.2f;
                if (ZoneWeights[i] > maxWeight)
                {
                    maxWeight = ZoneWeights[i];
                    maxIndex = i;
                }
            }
            MostCommonZone = (AttackZone)maxIndex;
        }
    }
}
