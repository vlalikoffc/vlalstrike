using System;
using System.Numerics;

namespace Vlbs.Server.Sim
{
    /// <summary>Константы из Player.prefab и MonoBehaviour403/MonoBehaviour226 6.1.4.</summary>
    public static class SimConstants
    {
        public const float FixedDeltaTime = 0.02f;
        public const float TickScale = 1.2f; // Time.deltaTime * 60 при тике 0.02
        public const float Gravity = -9.81f;

        public const float CapsuleRadius = 0.375f;
        public const float CapsuleHeight = 1.49f;
        public const float CapsuleCenterY = 0.745f;
        public const float SlopeLimit = 45f;
        public const float StepOffset = 0.3f;
        public const float SkinWidth = 0.0799908f;

        public const float Fast1 = 0.18f;
        public const float Fast2 = 0.17f;
        public const float Fast3 = 0.9f;
        public const float Fast4 = 0.35f;
        public const float Fast5 = 1f;
        public const float Fast6 = 1f;
        public const float Fast7 = 0.15f;
        public const float Fast8 = 1.1f;
        public const float Fast9 = 1.05f;
        public const float Fast10 = 0.2f;
        public const float Fast11 = 45f;
        public const float Fast12 = 0.15f;

        public const float GravityPerTickFactor = 0.002f;
        public const float InputAccel = 0.1f; // MonoBehaviour403.float01
        public const float ZeroTiny = 0.0001f;

        public const int GroundMask = -1749041173;
        public const int PlatformLayer = 28;

        // MB025: Shift (флаг61) — медленная ходьба x0.4, разворот спиной, bhop, surf.
        public const float SlowWalkScale = 0.4f;
        public const float BackwardScale = Fast3;
        public const float SurfSlopeDegrees = 30f;
        public const float SurfBuildPerTick = 2f;
        public const float SurfDecayDivisor = 3f;
        public const float SurfMax = 120f;
        public const float SurfImpulseScale = 0.0001f;
        public const float SurfInputScale = 0.01f;
        public const float BhopAirMinSpeedSq = 20f;
        public const float BhopFastAccel = 0.4f;
        public const float BhopFastSeconds = 5f;
        public const float BhopSlowSeconds = 0.5f;
        public const float BhopNormalAccel = Fast1;

        public const int MaxTimedImpulseSteps = 120;
        public const int DefaultActorSlots = 64;
    }

    /// <summary>Флаги MB025 (номер бита = номер поля flagNN).</summary>
    [Flags]
    public enum SimActorFlags : int
    {
        None = 0,
        Flag54 = 1 << 0,
        Flag55 = 1 << 1,
        Flag56 = 1 << 2,  // может двигаться
        Flag57 = 1 << 3,  // может смотреть
        Flag58 = 1 << 4,
        Flag59 = 1 << 5,
        Flag60 = 1 << 6,
        Flag61 = 1 << 7,  // Shift: медленная ходьба x0.4 (MB025.Method00420)
        Flag62 = 1 << 8,  // лестница/зафиксирован (cryptoBool3)
        Flag63 = 1 << 9,  // фиксация
        Flag64 = 1 << 10,
        Flag65 = 1 << 11, // урон от падения
        Flag66 = 1 << 12,
        Flag67 = 1 << 13,
        Flag68 = 1 << 14, // bhop
        Flag69 = 1 << 15, // внутренний bhop-твин
        Flag70 = 1 << 16, // auto jump
        Flag71 = 1 << 17, // surf
        Flag72 = 1 << 18, // surf на склоне
        Flag73 = 1 << 19, // surf-прыжок
        Flag74 = 1 << 20, // Jump удерживается

        Default = Flag56 | Flag57,
        MotionMask = Flag56 | Flag57 | Flag61 | Flag62 | Flag63 | Flag68 | Flag70 | Flag71 | Flag72 | Flag73 | Flag74
    }

    public struct SimInput
    {
        public float MoveX;
        public float MoveY;
        public bool JumpHeld;
        public bool SurfJump;
        public bool HasView;
        public float Yaw;
        public float Pitch;
        public uint Sequence;

        public static SimInput Move(float x, float y)
        {
            SimInput input = default;
            input.MoveX = x;
            input.MoveY = y;
            return input;
        }
    }

    public struct SimGroundHit
    {
        public bool Hit;
        public Vector3 Point;
        public Vector3 Normal;
        public int Layer;
        public int ShapeKey;
        public int PlatformIndex;
    }

    public struct SimMoveResult
    {
        public bool HitWall;
        public bool SteppedUp;
        public Vector3 LastNormal;
    }

    public struct PlatformPose
    {
        public Vector3 Center;
        public Quaternion Rotation;
        public float YawDegrees;
    }

    /// <summary>Состояние актёра в единицах MB226: скорость и импульс — смещение за тик / 1.2.</summary>
    public struct SimActor
    {
        public int Slot;
        public int Tick;
        public float TimeSeconds;

        public Vector3 Position;
        public float Yaw;
        public float Pitch;

        public Vector3 Velocity;
        public Vector3 Impulse;
        public float GravityVelocity;
        public float GravityVelocityPrev;
        public float LandingGravity;
        public float SlopeVelocity;
        public float DamageSpeed;
        public float SlideStartTime;
        public float LastSlideY;
        public float GroundPositionY;

        public float InputX;
        public float InputY;
        public float ControllerInputY;

        public Vector3 GroundNormal;
        public float GroundAngleDeg;
        public bool Grounded;
        public bool Flag344;
        public bool Flag345;
        public int CurrentGroundKey;
        public int PrevGroundKey;

        public bool CryptoBool3;
        public bool CryptoBool4;

        public bool LadderActive;
        public bool FixedActive;

        public float MoveAccel;
        public float Drag;
        public float BackwardScale;
        public float AirControl;
        public float Fast5;
        public float Fast6;
        public float JumpSpeed;
        public float VerticalDamping;
        public float ImpulseDamping;
        public float GravityScale;
        public float SlopeLimitFast;
        public float SlopeMultiplier;

        public float SurfSpeed;
        public bool BhopTweenActive;
        public float BhopStartAccel;
        public float BhopElapsed;
        public float BhopDuration;
        public float BhopTarget;

        public int PlatformIndex;
        public Vector3 PlatformLocalPos;
        public Vector3 PlatformLastPos;
        public float PlatformYaw;
        public Vector3 PrevPosition;
        public Vector3 ActualVelocity;
        public SimActorFlags Flags;

        public static SimActor Create(Vector3 feetPosition, float yaw = 0f)
        {
            SimActor actor = default;
            actor.Position = feetPosition;
            actor.Yaw = yaw;
            actor.GroundPositionY = feetPosition.Y;
            actor.PrevPosition = feetPosition;
            actor.GroundNormal = Vector3.UnitY;
            actor.CryptoBool4 = true;
            actor.PrevGroundKey = -1;
            actor.CurrentGroundKey = -1;
            actor.PlatformIndex = -1;
            actor.MoveAccel = SimConstants.Fast1;
            actor.Drag = SimConstants.Fast2;
            actor.BackwardScale = SimConstants.Fast3;
            actor.AirControl = SimConstants.Fast4;
            actor.Fast5 = SimConstants.Fast5;
            actor.Fast6 = SimConstants.Fast6;
            actor.JumpSpeed = SimConstants.Fast7;
            actor.VerticalDamping = SimConstants.Fast8;
            actor.ImpulseDamping = SimConstants.Fast9;
            actor.GravityScale = SimConstants.Fast10;
            actor.SlopeLimitFast = SimConstants.Fast11;
            actor.SlopeMultiplier = SimConstants.Fast12;
            actor.Flags = SimActorFlags.Default;
            return actor;
        }
    }
}
