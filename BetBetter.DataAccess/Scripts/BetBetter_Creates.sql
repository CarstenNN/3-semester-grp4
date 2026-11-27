DROP TABLE [Transaction];
DROP TABLE Bet;
DROP TABLE [Match];
DROP TABLE TeamLeague;
DROP TABLE Account;
DROP TABLE Team;
DROP TABLE League;
DROP TABLE BettingGroup

create table BettingGroup(
id int IDENTITY(1,1),
groupname varchar(20) NOT NULL,
maxMembers int NOT NULL

CONSTRAINT BettingGroupId PRIMARY KEY (id)
);

create table League(
id int IDENTITY(1,1),
leaguename varchar(20) not null,
season varchar(10) not null

CONSTRAINT LeagueId PRIMARY KEY (id)
);

create table Team(
id int IDENTITY(1,1),
teamname varchar(20) not null,
country varchar(20) not null

CONSTRAINT TeamId PRIMARY KEY (id)
);

create table TeamLeague(
teamId int not null,
leagueId int not null,

CONSTRAINT TeamLeagueId PRIMARY KEY (teamId, leagueId),
CONSTRAINT FK_TeamLeague_Team FOREIGN KEY (teamId) REFERENCES Team(id),
CONSTRAINT FK_TeamLeague_League FOREIGN KEY (leagueId) REFERENCES League(id)
);

create table [Match](
id int IDENTITY(1,1),
team1Id int not null,
team2Id int not null,
kickoff DateTime not null,
odds1 decimal(4,2) not null,
oddsx decimal(4,2) not null,
odds2 decimal(4,2) not null,
finalresult varchar(10) DEFAULT ('0-0')

CONSTRAINT MatchId PRIMARY KEY (id),

CONSTRAINT FK_Match_Team1 FOREIGN KEY (team1Id) REFERENCES Team(id),
CONSTRAINT FK_Match_Team2 FOREIGN KEY (team2Id) REFERENCES Team(id)
);

create table Account (
id int IDENTITY(1,1) not null,
firstname varchar(20) not null,
lastname varchar(20) not null,
email varchar(64) not null,
phone int not null,
dateOfBirth date not null,
[role] varchar(5) not null,
balance decimal(8,2) not null,
bettinggroupId int

CONSTRAINT AccountId PRIMARY KEY (id)

CONSTRAINT FK_BettingGroupId FOREIGN KEY (bettingGroupId) REFERENCES BettingGroup(id)
);

create table Bet (
id int IDENTITY(1,1) not null,
accountId int not null,
matchId int not null,
amount decimal(8,2) not null,
oddsAtPlacement decimal(4,2) not null,
selection char(1) not null,

CONSTRAINT BetId PRIMARY KEY (id),
CONSTRAINT CHKC_Bet_Selection CHECK (selection IN ('1', 'X', '2')),

CONSTRAINT FK_AccountId FOREIGN KEY (accountId) REFERENCES Account(id),
CONSTRAINT FK_MatchId FOREIGN KEY (matchId) REFERENCES [Match](id)
);

create table [Transaction] (
id int IDENTITY(1,1),
accountId int not null,
amount decimal(18, 2) not null,
[date] datetime DEFAULT SYSDATETIME(),

CONSTRAINT TransactionId PRIMARY KEY (id),
CONSTRAINT FK_AccountTransactionId FOREIGN KEY (AccountId) REFERENCES Account(id)
);