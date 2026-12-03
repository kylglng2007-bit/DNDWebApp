using System.Timers;

CREATE TABLE[dbo].[Armor] (
    [Id]        NVARCHAR(450) NOT NULL,
    [Name]      NVARCHAR (MAX) NOT NULL,
    [Tier]      NVARCHAR (MAX) NOT NULL,
    [BaseHpAdd] FLOAT (53)     NOT NULL,
    [BaseDef]   FLOAT (53)     NOT NULL,
    [StrMult]   FLOAT (53)     NOT NULL,
    [DexMult]   FLOAT (53)     NOT NULL,
    [IntMult]   FLOAT (53)     NOT NULL,
    [ConMult]   FLOAT (53)     NOT NULL,
    CONSTRAINT[PK_Armor] PRIMARY KEY CLUSTERED ([Id] ASC)
);

