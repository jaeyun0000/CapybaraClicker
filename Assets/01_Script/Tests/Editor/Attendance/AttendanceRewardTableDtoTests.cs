using System;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

// 서버가 보낸 출석 보상(DTO)으로 출석 보상 표 AttendanceRewardTable을 만들 수 있는지 확인하는 테스트.
public class AttendanceRewardTableDtoTests
{
    // 서버 CSV와 같은 기본 표: 골드 100 · 골드 100 · 젬 5 · 골드 100 · 골드 100 · 젬 5 · 젬 100.
    private const string ServerJson =
        "{\"rewards\":[" +
        "{\"day\":1,\"type\":\"Gold\",\"amount\":100}," +
        "{\"day\":2,\"type\":\"Gold\",\"amount\":100}," +
        "{\"day\":3,\"type\":\"Gem\",\"amount\":5}," +
        "{\"day\":4,\"type\":\"Gold\",\"amount\":100}," +
        "{\"day\":5,\"type\":\"Gold\",\"amount\":100}," +
        "{\"day\":6,\"type\":\"Gem\",\"amount\":5}," +
        "{\"day\":7,\"type\":\"Gem\",\"amount\":100}]}";

    // 서버 JSON을 DTO로 읽는다.
    private static AttendanceRewardTableDTO ReadServerJson()
    {
        return JsonUtility.FromJson<AttendanceRewardTableDTO>(ServerJson);
    }

    // 서버가 보내는 출석 보상 CSV와 같은 글자.
    private const string ServerCsv =
        "day,type,amount\n" +
        "1,Gold,100\n" +
        "2,Gold,100\n" +
        "3,Gem,5\n" +
        "4,Gold,100\n" +
        "5,Gold,100\n" +
        "6,Gem,5\n" +
        "7,Gem,100\n";

    [Test]
    public void 서버_CSV로_만든_표는_일차별_보상을_돌려준다()
    {
        // 서버 CSV를 CsvHelper로 읽어 표를 만든다.
        AttendanceRewardTableDTO dto = AttendanceRewardTableDTO.FromCsv(ServerCsv);
        AttendanceRewardTable table = new AttendanceRewardTable(dto.rewards, "서버");

        // 7줄을 읽었고, 1일차는 골드 100, 3일차는 젬 5, 7일차는 젬 100이다.
        Assert.That(dto.rewards.Count, Is.EqualTo(7));
        Assert.That(table.GetReward(1), Is.EqualTo(new Currency(CurrencyType.Gold, 100)));
        Assert.That(table.GetReward(3), Is.EqualTo(new Currency(CurrencyType.Gem, 5)));
        Assert.That(table.GetReward(7), Is.EqualTo(new Currency(CurrencyType.Gem, 100)));
    }

    [Test]
    public void CSV_앞의_BOM과_칸_공백은_무시한다()
    {
        // 맨 앞에 BOM이 붙고 칸 앞뒤에 공백이 있는 CSV를 읽는다.
        AttendanceRewardTableDTO dto = AttendanceRewardTableDTO.FromCsv("﻿" + ServerCsv.Replace(",", " , "));

        // 그래도 1일차는 골드 100으로 읽힌다.
        AttendanceRewardTable table = new AttendanceRewardTable(dto.rewards, "서버");
        Assert.That(table.GetReward(1), Is.EqualTo(new Currency(CurrencyType.Gold, 100)));
    }

    [Test]
    public void 금액_칸에_글자가_있으면_InvalidOperationException을_던진다()
    {
        // 3일차 금액을 글자로 바꾼다.
        string csv = ServerCsv.Replace("3,Gem,5", "3,Gem,many");

        // CSV를 읽지 못했다는 예외가 난다.
        InvalidOperationException exception = Assert.Throws<InvalidOperationException>(() => AttendanceRewardTableDTO.FromCsv(csv));
        Assert.That(exception.Message, Does.Contain("CSV"));
    }

    [Test]
    public void 머리줄이_없으면_InvalidOperationException을_던진다()
    {
        // 머리줄을 뺀 CSV를 읽으면 예외가 난다.
        string csv = ServerCsv.Replace("day,type,amount\n", string.Empty);
        Assert.Throws<InvalidOperationException>(() => AttendanceRewardTableDTO.FromCsv(csv));
    }

    [Test]
    public void 서버_JSON으로_만든_표는_일차별_보상을_돌려준다()
    {
        // 서버 JSON으로 표를 만든다.
        AttendanceRewardTable table = new AttendanceRewardTable(ReadServerJson().rewards, "서버");

        // 1일차는 골드 100, 3일차는 젬 5, 7일차는 젬 100이다.
        Assert.That(table.GetReward(1), Is.EqualTo(new Currency(CurrencyType.Gold, 100)));
        Assert.That(table.GetReward(3), Is.EqualTo(new Currency(CurrencyType.Gem, 5)));
        Assert.That(table.GetReward(7), Is.EqualTo(new Currency(CurrencyType.Gem, 100)));
    }

    [Test]
    public void 모르는_재화_이름이_있으면_예외를_던진다()
    {
        // 2일차 재화 이름을 모르는 글자로 바꾼다.
        AttendanceRewardTableDTO dto = ReadServerJson();
        dto.rewards[1].type = "Diamond";

        // 표를 만들 때 몇 일차의 어떤 값인지 알려 주는 예외가 난다.
        InvalidOperationException exception = Assert.Throws<InvalidOperationException>(() => new AttendanceRewardTable(dto.rewards, "서버"));
        Assert.That(exception.Message, Does.Contain("2일차").And.Contain("Diamond"));
    }

    [Test]
    public void 일곱_줄이_아니면_예외를_던진다()
    {
        // 마지막 줄을 뺀다.
        AttendanceRewardTableDTO dto = ReadServerJson();
        dto.rewards.RemoveAt(dto.rewards.Count - 1);

        // 줄 수가 틀렸다는 예외가 난다.
        InvalidOperationException exception = Assert.Throws<InvalidOperationException>(() => new AttendanceRewardTable(dto.rewards, "서버"));
        Assert.That(exception.Message, Does.Contain("7줄"));
    }

    [Test]
    public void 금액이_0이면_예외를_던진다()
    {
        // 4일차 금액을 0으로 바꾼다.
        AttendanceRewardTableDTO dto = ReadServerJson();
        dto.rewards[3].amount = 0;

        // 금액이 틀렸다는 예외가 난다.
        InvalidOperationException exception = Assert.Throws<InvalidOperationException>(() => new AttendanceRewardTable(dto.rewards, "서버"));
        Assert.That(exception.Message, Does.Contain("4일차"));
    }

    [Test]
    public void 보상_목록이_없으면_예외를_던진다()
    {
        // 목록 없이 표를 만들면 예외가 난다.
        Assert.Throws<ArgumentNullException>(() => new AttendanceRewardTable(null, "서버"));
    }

    [Test]
    public void 일차가_범위_밖이면_예외를_던진다()
    {
        // 서버 JSON으로 표를 만든다.
        AttendanceRewardTable table = new AttendanceRewardTable(ReadServerJson().rewards, "서버");

        // 0일차와 8일차는 범위 예외다.
        Assert.Throws<ArgumentOutOfRangeException>(() => table.GetReward(0));
        Assert.Throws<ArgumentOutOfRangeException>(() => table.GetReward(8));
    }

    [Test]
    public void 숫자_글자는_정의된_재화일_때만_받는다()
    {
        // "1"은 젬(1)으로 읽힌다.
        AttendanceRewardTableDTO dto = ReadServerJson();
        dto.rewards[0].type = "1";
        AttendanceRewardTable table = new AttendanceRewardTable(dto.rewards, "서버");
        Assert.That(table.GetReward(1).Type, Is.EqualTo(CurrencyType.Gem));

        // "2"는 Count라서 재화가 아니다.
        dto.rewards[0].type = "2";
        Assert.Throws<InvalidOperationException>(() => new AttendanceRewardTable(dto.rewards, "서버"));
    }
}
