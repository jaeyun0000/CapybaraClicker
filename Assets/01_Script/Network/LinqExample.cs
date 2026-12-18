using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// LINQ(Language Integrated Query, 언어 통합 쿼리)를 연습하는 예제.
// 배열, 리스트, 데이터베이스 같은 데이터를 같은 문법으로 고르고(Where), 정렬하고(OrderBy), 바꾸고(Select), 묶고(GroupBy), 세는(Count) 방법을 보여 준다.
// TaskScene의 LinqExample 오브젝트에 붙어 있고, Play하면 결과를 Console에 찍는다.

// 예제에 쓰는 학생 한 명.
public class Student
{
    public string Name { get; set; }
    public int Age { get; set; }
    public string Address { get; set; }

    public override string ToString()
    {
        return $"{Name}({Age}) in {Address}";
    }
}

// 예제에 쓰는 게임 프로젝트 팀원 한 명.
public class GameProject
{
    public string Name { get; set; }
    public int Team { get; set; }
    public string TeamName { get; set; }

    public override string ToString()
    {
        return $"{Team}팀 {TeamName}: {Name}";
    }
}

public class LinqExample : MonoBehaviour
{
    private readonly List<Student> _students = new List<Student>
    {
        new Student { Name = "김철수", Age = 36, Address = "서울" },
        new Student { Name = "정우재", Age = 24, Address = "경기" },
        new Student { Name = "하지호", Age = 32, Address = "경기" },
        new Student { Name = "오나현", Age = 21, Address = "서울" },
        new Student { Name = "김민석", Age = 22, Address = "인천" },
        new Student { Name = "김상곤", Age = 30, Address = "경기" },
    };

    private readonly List<GameProject> _gameProjects = new List<GameProject>
    {
        new GameProject { Name = "김예찬", Team = 1, TeamName = "일망타진" },
        new GameProject { Name = "장준혁", Team = 1, TeamName = "일망타진" },
        new GameProject { Name = "심호승", Team = 1, TeamName = "일망타진" },
        new GameProject { Name = "임찬영", Team = 1, TeamName = "일망타진" },
        new GameProject { Name = "박욱영", Team = 2, TeamName = "이판사판" },
        new GameProject { Name = "김민수", Team = 2, TeamName = "이판사판" },
        new GameProject { Name = "박철규", Team = 2, TeamName = "이판사판" },
        new GameProject { Name = "홍준순", Team = 2, TeamName = "이판사판" },
        new GameProject { Name = "남경원", Team = 3, TeamName = "삼뜨라용마인" },
        new GameProject { Name = "이양빈", Team = 3, TeamName = "삼뜨라용마인" },
        new GameProject { Name = "정재윤", Team = 3, TeamName = "삼뜨라용마인" },
        new GameProject { Name = "박현서", Team = 3, TeamName = "삼뜨라용마인" },
        new GameProject { Name = "송재현", Team = 4, TeamName = "사줘참치" },
        new GameProject { Name = "송재욱", Team = 4, TeamName = "사줘참치" },
        new GameProject { Name = "김문규", Team = 4, TeamName = "사줘참치" },
        new GameProject { Name = "김호준", Team = 4, TeamName = "사줘참치" },
        new GameProject { Name = "정우재", Team = 5, TeamName = "카카오톡" },
        new GameProject { Name = "강윤민", Team = 5, TeamName = "카카오톡" },
        new GameProject { Name = "이혜원", Team = 5, TeamName = "카카오톡" },
        new GameProject { Name = "김민석", Team = 5, TeamName = "카카오톡" },
        new GameProject { Name = "김상곤", Team = 6, TeamName = "육퀴즈" },
        new GameProject { Name = "성주열", Team = 6, TeamName = "육퀴즈" },
        new GameProject { Name = "오나현", Team = 6, TeamName = "육퀴즈" },
        new GameProject { Name = "정성훈", Team = 6, TeamName = "육퀴즈" },
        new GameProject { Name = "황유찬", Team = 6, TeamName = "육퀴즈" },
        new GameProject { Name = "하지호", Team = 7, TeamName = "칠성사이다" },
        new GameProject { Name = "안광희", Team = 7, TeamName = "칠성사이다" },
        new GameProject { Name = "유승훈", Team = 7, TeamName = "칠성사이다" },
        new GameProject { Name = "조규혁", Team = 7, TeamName = "칠성사이다" },
        new GameProject { Name = "최재원", Team = 7, TeamName = "칠성사이다" },
    };

    private void Start()
    {
        // Where: 조건에 맞는 데이터만 골라낸다. 경기에 살면서 30살 이상인 사람만 고른다.
        IEnumerable<Student> gyeonggiOver30 = _students.Where(student => student.Age >= 30 && student.Address == "경기");
        Debug.Log("[Where] 경기에 사는 30살 이상: " + string.Join(", ", gyeonggiOver30));

        // 메서드 체이닝: 각 메서드가 다시 목록을 돌려주므로 점(.)으로 계속 이어 붙인다.
        // OrderBy는 오름차순, OrderByDescending은 내림차순이다. Select는 결과에서 원하는 값(이름)만 꺼낸다.
        IEnumerable<string> gyeonggiOver30Names = _students
            .Where(student => student.Age >= 30 && student.Address == "경기")
            .OrderBy(student => student.Age)
            .Select(student => student.Name);
        Debug.Log("[Where + OrderBy + Select] 나이순 이름: " + string.Join(", ", gyeonggiOver30Names));

        // GroupBy: 기준 값(주소)이 같은 것끼리 묶는다. 묶음마다 Key(주소)와 그 묶음의 학생들이 있다.
        IEnumerable<IGrouping<string, Student>> addressGroups = _students.GroupBy(student => student.Address);
        foreach (IGrouping<string, Student> group in addressGroups)
        {
            Debug.Log($"[GroupBy] {group.Key}: " + string.Join(", ", group));
        }

        // 집계: 조건에 맞는 수, 합계, 평균, 최댓값, 최솟값을 한 줄로 구한다.
        Debug.Log($"[집계] 30살 이상 {_students.Count(student => student.Age >= 30)}명, 나이 합 {_students.Sum(student => student.Age)}, " +
                  $"평균 {_students.Average(student => student.Age):0.0}, 최고 {_students.Max(student => student.Age)}, 최저 {_students.Min(student => student.Age)}");

        // Take: 앞에서 몇 개만 가져온다. 나이 많은 두 사람.
        IEnumerable<Student> oldestTwo = _students.OrderByDescending(student => student.Age).Take(2);
        Debug.Log("[Take] 나이 많은 두 사람: " + string.Join(", ", oldestTwo));

        // Skip: 앞에서 몇 개를 건너뛴다. 두 명을 건너뛰고 한 명을 가져오면 세 번째로 나이 많은 사람이다.
        Student thirdOldest = _students.OrderByDescending(student => student.Age).Skip(2).First();
        Debug.Log("[Skip] 세 번째로 나이 많은 사람: " + thirdOldest);

        // Distinct: 겹치는 값을 하나만 남긴다. 팀원마다 팀 이름이 반복되므로 겹치지 않는 팀 이름만 남긴다.
        IEnumerable<string> teamNames = _gameProjects.Select(gameProject => gameProject.TeamName).Distinct();
        Debug.Log("[Distinct] 팀 이름: " + string.Join(", ", teamNames));
    }
}
