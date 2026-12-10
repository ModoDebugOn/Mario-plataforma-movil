using System.Numerics;
using NUnit.Framework;
using Platform.Application;
using Platform.Domain;

namespace Platform.Tests
{
    public class CarryTests
    {
        private const float Dt = 0.02f;

        private class FakeOutput : IPlatformOutput
        {
            public CarryState Last;
            public void Show(CarryState state) { Last = state; }
        }

        private static CarryFrame Moving(Vector3 velocity, bool onPlatform = true)
        {
            return new CarryFrame
            {
                CharacterPosition = new Vector3(0, 1, 0),
                PlatformCenter = Vector3.Zero,
                PlatformDisplacement = velocity * Dt,
                OnPlatform = onPlatform,
                DeltaTime = Dt
            };
        }

        // ---- Domain ----

        [Test]
        public void FootProbe_DetectsSurfaceWithinRay()
        {
            Assert.IsTrue(FootProbe.IsOnTop(1.05f, 1f, 0.1f));
            Assert.IsFalse(FootProbe.IsOnTop(1.3f, 1f, 0.1f));
            Assert.IsFalse(FootProbe.IsOnTop(0.5f, 1f, 0.1f));
        }

        [Test]
        public void RotatingPlatform_SpeedGrowsWithDistance()
        {
            float near = RotatingPlatform.SpeedAt(1f, 90f), far = RotatingPlatform.SpeedAt(4f, 90f);
            Assert.AreEqual(4f * near, far, 0.001f);
            Assert.AreEqual(2f * 3.14159f, far, 0.01f);
        }

        [Test]
        public void RotatingPlatform_NinetyDegreesMovesPointAroundCentre()
        {
            // Turning around X by 90°: a point 2 m ahead along the course (0,0,2) ends up 2 m below (0,-2,0),
            // so it moves (0,-2,-2). Seen from the side camera (+Z to the right) that is clockwise.
            Vector3 move = RotatingPlatform.PointDisplacement(new Vector3(0, 0, 2), Vector3.Zero, Vector3.Zero, 90f);
            Assert.AreEqual(0f, move.X, 0.001f);
            Assert.AreEqual(-2f, move.Y, 0.001f);
            Assert.AreEqual(-2f, move.Z, 0.001f);
        }

        [Test]
        public void RotatingPlatform_PointAtTheCentreDoesNotMoveWhenTurning()
        {
            Vector3 move = RotatingPlatform.PointDisplacement(new Vector3(0, 3, 5), new Vector3(0, 3, 5), Vector3.Zero, 30f);
            Assert.AreEqual(0f, move.Length(), 0.0001f);
        }

        [Test]
        public void RotatingPlatform_DistanceIsMeasuredInTheTurningPlane()
        {
            // The X axis (towards the camera) does not count.
            Assert.AreEqual(5f, RotatingPlatform.DistanceToCenter(new Vector3(9, 4, 0), new Vector3(0, 0, 3)), 0.001f);
        }

        [Test]
        public void FrictionDrag_GripFadesBetweenLimits()
        {
            var drag = new FrictionDrag(new PlatformSettings());
            Assert.AreEqual(1f, drag.GripAt(2f), 0.001f);
            Assert.AreEqual(0.5f, drag.GripAt(3.25f), 0.001f);
            Assert.AreEqual(0f, drag.GripAt(4.5f), 0.001f);
            Assert.AreEqual(0f, drag.GripAt(6f), 0.001f);
        }

        [Test]
        public void JumpCarry_KeepsOrLoses()
        {
            var v = new Vector3(2, 0, 0);
            Assert.AreEqual(v, JumpCarry.Resolve(v, true));
            Assert.AreEqual(Vector3.Zero, JumpCarry.Resolve(v, false));
        }

        // ---- F1 ----

        [Test]
        public void None_NeverMovesTheCharacter()
        {
            var r = new NoCarry().Advance(Moving(new Vector3(5, 0, 0)));
            Assert.AreEqual(Vector3.Zero, r.Displacement);
        }

        // ---- F2 ----

        [Test]
        public void Friction_CarriesAtSlowSpeed()
        {
            var use = new FrictionCarry(new PlatformSettings());
            CarryResult r = default;
            for (int i = 0; i < 25; i++) r = use.Advance(Moving(new Vector3(2, 0, 0)));
            Assert.AreEqual(2f, r.CarriedVelocity.X, 0.001f);
        }

        [Test]
        public void Friction_FailsAtHighSpeed()
        {
            var use = new FrictionCarry(new PlatformSettings());
            CarryResult r = default;
            for (int i = 0; i < 100; i++) r = use.Advance(Moving(new Vector3(6, 0, 0)));
            Assert.AreEqual(0f, r.CarriedVelocity.X, 0.001f);
        }

        [Test]
        public void Friction_ForgetsWhenLeavingPlatform()
        {
            var use = new FrictionCarry(new PlatformSettings());
            for (int i = 0; i < 25; i++) use.Advance(Moving(new Vector3(2, 0, 0)));
            var r = use.Advance(Moving(new Vector3(2, 0, 0), false));
            Assert.AreEqual(Vector3.Zero, r.CarriedVelocity);
        }

        // ---- F3 ----

        [Test]
        public void Parented_TurnsWithThePlatform()
        {
            var f = Moving(Vector3.Zero);
            f.PlatformTurnDelta = 3f;
            var r = new ParentedCarry().Advance(f);
            Assert.AreEqual(3f, r.TurnDelta, 0.001f);
        }

        // ---- F4 ----

        [Test]
        public void Inherited_FollowsThePlatformExactly()
        {
            var r = new InheritedDisplacementCarry().Advance(Moving(new Vector3(4, 0, 1)));
            Assert.AreEqual(4f * Dt, r.Displacement.X, 0.0001f);
            Assert.AreEqual(1f * Dt, r.Displacement.Z, 0.0001f);
            Assert.AreEqual(0f, r.TurnDelta);
        }

        [Test]
        public void Inherited_NotOnPlatform_NoMove()
        {
            var r = new InheritedDisplacementCarry().Advance(Moving(new Vector3(4, 0, 0), false));
            Assert.AreEqual(Vector3.Zero, r.Displacement);
        }

        [Test]
        public void Inherited_ElevatorGoingDown_MovesDown()
        {
            var r = new InheritedDisplacementCarry().Advance(Moving(new Vector3(0, -3, 0)));
            Assert.Less(r.Displacement.Y, 0f);
        }

        [Test]
        public void Inherited_ElevatorGoingUp_MovesUp()
        {
            var r = new InheritedDisplacementCarry().Advance(Moving(new Vector3(0, 3, 0)));
            Assert.AreEqual(3f * Dt, r.Displacement.Y, 0.0001f);
        }

        [Test]
        public void Friction_VerticalIsLeftToContact()
        {
            var use = new FrictionCarry(new PlatformSettings());
            var r = use.Advance(Moving(new Vector3(0, -3, 0)));
            Assert.AreEqual(0f, r.Displacement.Y, 0.0001f);
        }

        [Test]
        public void Inherited_FarFromCentreMovesMoreOnARotatingPlatform()
        {
            var near = Moving(Vector3.Zero); near.CharacterPosition = new Vector3(0, 0, 0.5f); near.PlatformTurnDelta = 2f;
            var far = near; far.CharacterPosition = new Vector3(0, 0, 4f);
            var use = new InheritedDisplacementCarry();
            Assert.Greater(use.Advance(far).Displacement.Length(), use.Advance(near).Displacement.Length() * 7f);
        }

        // ---- Conveyor belt: the surface slides, the platform does not move ----

        private static CarryFrame Belt(float speed)
        {
            var f = Moving(Vector3.Zero);
            f.SurfaceVelocity = new Vector3(speed, 0, 0);
            return f;
        }

        [Test]
        public void Belt_NoneAndParentedDoNotCarry()
        {
            Assert.AreEqual(Vector3.Zero, new NoCarry().Advance(Belt(3)).Displacement);
            Assert.AreEqual(Vector3.Zero, new ParentedCarry().Advance(Belt(3)).Displacement);
        }

        [Test]
        public void Belt_InheritedCarriesAtTheSurfaceSpeed()
        {
            var r = new InheritedDisplacementCarry().Advance(Belt(3));
            Assert.AreEqual(3f * Dt, r.Displacement.X, 0.0001f);
            Assert.AreEqual(3f, r.CarriedVelocity.X, 0.001f);
        }

        [Test]
        public void Belt_FrictionCarriesSlowButNotFast()
        {
            foreach (var test in new[] { (speed: 2f, expected: 2f), (speed: 8f, expected: 0f) })
            {
                var use = new FrictionCarry(new PlatformSettings());
                CarryResult r = default;
                for (int i = 0; i < 100; i++) r = use.Advance(Belt(test.speed));
                Assert.AreEqual(test.expected, r.CarriedVelocity.X, 0.001f, "speed " + test.speed);
            }
        }

        [Test]
        public void Belt_SessionReportsTheSurfaceSpeedAndJumpKeepsIt()
        {
            var output = new FakeOutput();
            var session = new CarrySession(new PlatformSettings(), output);
            session.Advance(Belt(3));
            Assert.AreEqual(3f, output.Last.PlatformVelocity.X, 0.001f);
            Assert.AreEqual(3f, session.Jump().X, 0.001f);
        }

        // ---- Same result at 50 Hz and 60 Hz ----

        private static Vector3 TotalMove(ICarryUseCase use, float dt, bool rotating)
        {
            Vector3 total = Vector3.Zero;
            int steps = (int)System.Math.Round(1f / dt);
            for (int i = 0; i < steps; i++)
            {
                var f = new CarryFrame
                {
                    CharacterPosition = new Vector3(2, 1, 0),
                    PlatformCenter = Vector3.Zero,
                    PlatformDisplacement = new Vector3(3, 0, 0) * dt,
                    PlatformTurnDelta = 0f,
                    OnPlatform = true,
                    DeltaTime = dt
                };
                total += use.Advance(f).Displacement;
            }
            return total;
        }

        [Test]
        public void SameTotalMoveAt50And60Hz_NoneParentedInherited()
        {
            foreach (ICarryUseCase use in new ICarryUseCase[] { new NoCarry(), new ParentedCarry(), new InheritedDisplacementCarry() })
            {
                Vector3 a = TotalMove(use, 0.02f, false), b = TotalMove(use, 1f / 60f, false);
                Assert.AreEqual(a.X, b.X, 0.001f, use.Mode.ToString());
            }
        }

        [Test]
        public void Friction_ReachesPlatformSpeedAt50And60Hz()
        {
            foreach (float dt in new[] { 0.02f, 1f / 60f })
            {
                var use = new FrictionCarry(new PlatformSettings());
                CarryResult r = default;
                int steps = (int)System.Math.Round(1f / dt);
                for (int i = 0; i < steps; i++)
                    r = use.Advance(new CarryFrame
                    {
                        CharacterPosition = new Vector3(0, 1, 0), PlatformCenter = Vector3.Zero,
                        PlatformDisplacement = new Vector3(2, 0, 0) * dt, OnPlatform = true, DeltaTime = dt
                    });
                Assert.AreEqual(2f, r.CarriedVelocity.X, 0.001f);
            }
        }

        // ---- Session ----

        [Test]
        public void Session_SwitchesModesAndPublishesState()
        {
            var output = new FakeOutput();
            var session = new CarrySession(new PlatformSettings(), output);
            session.SetMode(CarryMode.None);
            session.Advance(Moving(new Vector3(2, 0, 0)));
            Assert.AreEqual(CarryMode.None, output.Last.Mode);
            Assert.AreEqual(2f, output.Last.PlatformVelocity.X, 0.001f);
            Assert.AreEqual(0f, output.Last.CarriedVelocity.X, 0.001f);
        }

        [Test]
        public void Session_PublishesTurnOnlyWhenParented()
        {
            var output = new FakeOutput();
            var session = new CarrySession(new PlatformSettings(), output);
            var f = Moving(Vector3.Zero);
            f.PlatformTurnDelta = 1f;

            session.SetMode(CarryMode.Parented);
            session.Advance(f);
            Assert.AreEqual(1f / Dt, output.Last.TurnSpeed, 0.01f);

            session.SetMode(CarryMode.InheritedDisplacement);
            session.Advance(f);
            Assert.AreEqual(0f, output.Last.TurnSpeed, 0.0001f);
        }

        [Test]
        public void Session_JumpKeepsPlatformVelocityWhenSwitchOn()
        {
            var session = new CarrySession(new PlatformSettings(), new FakeOutput());
            session.Advance(Moving(new Vector3(3, 0, 0)));
            Assert.AreEqual(3f, session.Jump().X, 0.001f);
        }

        [Test]
        public void Session_JumpLosesVelocityWhenSwitchOff()
        {
            var session = new CarrySession(new PlatformSettings(), new FakeOutput());
            session.SetKeepVelocityOnJump(false);
            session.Advance(Moving(new Vector3(3, 0, 0)));
            Assert.AreEqual(Vector3.Zero, session.Jump());
        }

        [Test]
        public void Session_JumpOffPlatformGivesNothing()
        {
            var session = new CarrySession(new PlatformSettings(), new FakeOutput());
            session.Advance(Moving(new Vector3(3, 0, 0), false));
            Assert.AreEqual(Vector3.Zero, session.Jump());
        }
    }
}
