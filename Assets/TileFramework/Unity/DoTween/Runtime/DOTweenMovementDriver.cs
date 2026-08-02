using DG.Tweening;
using UnityEngine;

using TileFramework.Core.Math;
using TileFramework.Core.Movement;
using TileFramework.Unity.Mapping;

namespace TileFramework.Unity.DOTween
{
    public sealed class DOTweenMovementDriver :
        IMovementDriver
    {
        private readonly Transform _target;
        private readonly IGridWorldMapper _mapper;
        private readonly float _duration;


        private Tween _tween;


        public TileCoordinate CurrentTile { get; private set; }

        public TileCoordinate FromTile { get; private set; }

        public TileCoordinate ToTile { get; private set; }


        public bool HasArrived { get; private set; }


        public float Progress { get; private set; }
        private readonly Ease _ease;
        public bool IsMoving
        {
            get;
            private set;
        }

        public DOTweenMovementDriver(
            Transform target,
            IGridWorldMapper mapper,
            float tilesPerSecond,
            Ease ease)
        {
            _target = target;
            _mapper = mapper;
            _duration = 1f / tilesPerSecond;
            _ease = ease;
        }

        public void Begin(
            TileCoordinate start)
        {
            _tween?.Kill();

            CurrentTile = start;
            FromTile = start;
            ToTile = start;

            Progress = 0f;
            HasArrived = true;
            IsMoving = false;

            _target.position =
                _mapper.TileToWorld(start);
        }

        public void MoveTo(
            TileCoordinate destination)
        {
            _tween?.Kill();

            FromTile = CurrentTile;
            ToTile = destination;

            HasArrived = false;
            IsMoving = true;
            Progress = 0f;

            Vector3 target =
                _mapper.TileToWorld(destination);


            _tween =
                _target.DOMove(
                        target,
                        _duration)
                    .SetEase(
                        _ease)
                    .OnUpdate(() =>
                    {
                        Progress =
                            _tween.ElapsedPercentage();
                    })
                    .OnComplete(() =>
                    {
                        CurrentTile = destination;
                        Progress = 1f;
                        HasArrived = true;
                        IsMoving = false;
                    });
        }


        public void Tick(
            float deltaTime)
        {
            // DOTween owns interpolation.
            // Intentionally empty.
        }

        public void Stop()
        {
            _tween?.Kill();

            HasArrived = true;
            IsMoving = false;
            Progress = 0f;
        }
    }
}