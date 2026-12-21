using System.Collections.Generic;
using Cysharp.Threading.Tasks;

// 공지 목록을 불러오는 약속.
public interface INoticeRepository
{
    // 공지를 번호 순으로 모두 돌려준다. 불러오지 못하면 null을 돌려준다.
    UniTask<IReadOnlyList<Notice>> LoadAllAsync();
}