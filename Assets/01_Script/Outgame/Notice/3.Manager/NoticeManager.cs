using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

// 공지 목록을 불러와 들고, 정해 둔 분마다 다시 불러와 알리는 싱글톤 매니저.
public class NoticeManager : SingletonBehaviour<NoticeManager>
{
    [SerializeField] private float _refreshMinutes = 5f;

    private INoticeRepository _repository;
    private IReadOnlyList<Notice> _notices = Array.Empty<Notice>();
    private bool _hasLoaded;

    // 공지를 불러올 때마다(성공이든 실패든) 한 번 낸다.
    public event Action OnNoticesChanged;

    // 지금 들고 있는 공지. 번호 순이다.
    public IReadOnlyList<Notice> Notices => _notices;

    // 한 번도 불러오지 못했으면 true. 한 번이라도 받았으면 다음에 실패해도 받은 목록을 그대로 보여 준다.
    public bool IsLoadFailed { get; private set; }

    protected override void OnAwake()
    {
        // 다시 불러오는 간격이 0분 이하면 쉬지 않고 불러오게 되므로 막는다.
        if (_refreshMinutes <= 0f)
        {
            throw new InvalidOperationException("공지를 다시 불러오는 간격은 0분보다 커야 합니다.");
        }

        // 공지는 Supabase에서 바로 읽는다.
        _repository = new SupabaseNoticeRepository();

        // 지금 한 번 불러오고, 그 뒤로 정해 둔 분마다 다시 불러온다. 오브젝트가 사라지면 멈춘다.
        RunAutoRefreshAsync(destroyCancellationToken).Forget();
    }

    private async UniTaskVoid RunAutoRefreshAsync(CancellationToken token)
    {
        while (!token.IsCancellationRequested)
        {
            // 공지를 불러온다. 기다리는 사이 오브젝트가 사라졌으면 멈춘다.
            IReadOnlyList<Notice> notices = await _repository.LoadAllAsync();
            if (token.IsCancellationRequested)
            {
                return;
            }

            // 받았으면 바꿔 들고, 못 받았으면 한 번도 받은 적이 없을 때만 실패로 둔다.
            if (notices != null)
            {
                _notices = notices;
                _hasLoaded = true;
                IsLoadFailed = false;
            }
            else
            {
                IsLoadFailed = !_hasLoaded;
            }

            // 화면이 다시 그리도록 알린다.
            OnNoticesChanged?.Invoke();

            // 정해 둔 분만큼 기다린다. 오브젝트가 사라지면 멈춘다.
            bool isCanceled = await UniTask.Delay(TimeSpan.FromMinutes(_refreshMinutes), cancellationToken: token).SuppressCancellationThrow();
            if (isCanceled)
            {
                return;
            }
        }
    }
}