CREATE TABLE People (
    Person_Id INT PRIMARY KEY,
    Personal_Name NVARCHAR(50),
    Family_Name NVARCHAR(50),
    Gender NVARCHAR(10), 
    Father_Id INT NULL,
    Mother_Id INT NULL,
    Spouse_Id INT NULL
);


CREATE TABLE FamilyRelations (
    Person_Id INT,
    Relative_Id INT,
    Connection_Type NVARCHAR(20)
);

INSERT INTO FamilyRelations
SELECT Person_Id, Father_Id, N'אב'
FROM People WHERE Father_Id IS NOT NULL
UNION ALL
SELECT Person_Id, Mother_Id, N'אם'
FROM People WHERE Mother_Id IS NOT NULL;

INSERT INTO FamilyRelations
SELECT Person_Id, Spouse_Id,
       CASE WHEN Gender = N'זכר' THEN N'בת זוג' ELSE N'בן זוג' END
FROM People WHERE Spouse_Id IS NOT NULL;

INSERT INTO FamilyRelations
SELECT p1.Person_Id, p2.Person_Id,
       CASE WHEN p2.Gender = N'זכר' THEN N'אח' ELSE N'אחות' END
FROM People p1
JOIN People p2 ON p1.Father_Id = p2.Father_Id AND p1.Mother_Id = p2.Mother_Id
WHERE p1.Person_Id <> p2.Person_Id;

INSERT INTO FamilyRelations
SELECT Father_Id, Person_Id,
       CASE WHEN Gender = N'זכר' THEN N'בן' ELSE N'בת' END
FROM People WHERE Father_Id IS NOT NULL
UNION ALL
SELECT Mother_Id, Person_Id,
       CASE WHEN Gender = N'זכר' THEN N'בן' ELSE N'בת' END
FROM People WHERE Mother_Id IS NOT NULL;

ALTER TRIGGER TriggerUpdateSpouse
ON People
AFTER INSERT, UPDATE
AS
BEGIN
    UPDATE P2
    SET Spouse_Id = I.Person_Id
    FROM People P2
    JOIN inserted I ON I.Person_Id = P2.Spouse_Id
    WHERE P2.Person_Id <> I.Person_Id AND P2.Spouse_Id IS NULL;

    UPDATE P2
    SET Spouse_Id = I.Person_Id
    FROM People P2
    JOIN inserted I ON I.Spouse_Id = P2.Person_Id
    WHERE P2.Person_Id <> I.Person_Id AND P2.Spouse_Id IS NULL;
END;


