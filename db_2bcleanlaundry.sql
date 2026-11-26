-- phpMyAdmin SQL Dump
-- version 5.2.1
-- https://www.phpmyadmin.net/
--
-- Host: 127.0.0.1
-- Generation Time: Nov 14, 2025 at 04:48 PM
-- Server version: 10.4.32-MariaDB
-- PHP Version: 8.2.12

SET SQL_MODE = "NO_AUTO_VALUE_ON_ZERO";
START TRANSACTION;
SET time_zone = "+00:00";


/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!40101 SET NAMES utf8mb4 */;

--
-- Database: `db_2bcleanlaundry`
--

-- --------------------------------------------------------

--
-- Table structure for table `tbl_account_creation_logs`
--

CREATE TABLE `tbl_account_creation_logs` (
  `CreationLogID` int(11) NOT NULL,
  `CreatorID` int(11) NOT NULL,
  `CreateeID` int(11) NOT NULL,
  `ActionType` enum('CREATE','UPDATE') NOT NULL,
  `ActionTime` datetime DEFAULT current_timestamp()
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `tbl_account_creation_logs`
--

INSERT INTO `tbl_account_creation_logs` (`CreationLogID`, `CreatorID`, `CreateeID`, `ActionType`, `ActionTime`) VALUES
(1, 20, 23, 'CREATE', '2025-11-10 21:21:21'),
(2, 20, 24, 'CREATE', '2025-11-10 21:43:07'),
(3, 20, 24, 'UPDATE', '2025-11-10 21:44:23'),
(4, 20, 25, 'CREATE', '2025-11-10 22:16:52'),
(5, 20, 20, 'UPDATE', '2025-11-12 20:52:12'),
(6, 20, 20, 'UPDATE', '2025-11-13 06:58:54'),
(7, 20, 25, 'UPDATE', '2025-11-13 07:00:57'),
(8, 20, 20, 'UPDATE', '2025-11-13 10:09:17');

-- --------------------------------------------------------

--
-- Table structure for table `tbl_attendance`
--

CREATE TABLE `tbl_attendance` (
  `AttendanceID` int(11) NOT NULL,
  `UserInfoID` int(11) NOT NULL,
  `ClockIn` datetime DEFAULT NULL,
  `ClockOut` datetime DEFAULT NULL,
  `TotalTime` time DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `tbl_attendance`
--

INSERT INTO `tbl_attendance` (`AttendanceID`, `UserInfoID`, `ClockIn`, `ClockOut`, `TotalTime`) VALUES
(9, 20, '2025-11-10 18:32:32', '2025-11-10 18:35:04', '00:02:32'),
(10, 20, '2025-11-10 18:41:05', '2025-11-10 18:43:00', '00:01:55'),
(13, 20, '2025-11-10 22:13:56', '2025-11-10 22:17:19', '00:03:23'),
(24, 22, '2025-11-11 23:49:32', '2025-11-11 23:49:48', '00:00:16'),
(25, 22, '2025-11-11 23:55:28', '2025-11-11 23:56:16', '00:00:48'),
(29, 20, '2025-11-12 06:42:25', '2025-11-12 06:46:05', '00:03:40'),
(30, 22, '2025-11-12 06:48:25', '2025-11-12 06:50:25', '00:02:00'),
(31, 22, '2025-11-12 08:51:51', '2025-11-12 08:52:44', '00:00:53'),
(34, 22, '2025-11-12 10:01:27', '2025-11-12 10:05:12', '00:03:45'),
(35, 22, '2025-11-12 10:21:21', '2025-11-12 10:23:03', '00:01:42'),
(36, 22, '2025-11-12 13:41:53', '2025-11-12 13:42:44', '00:00:51'),
(38, 22, '2025-11-12 13:48:39', '2025-11-12 13:49:58', '00:01:19'),
(43, 22, '2025-11-12 14:31:12', '2025-11-12 14:33:39', '00:02:27'),
(44, 22, '2025-11-12 14:39:25', '2025-11-12 14:40:06', '00:00:41'),
(45, 22, '2025-11-12 14:57:30', '2025-11-12 15:00:23', '00:02:53'),
(53, 22, '2025-11-12 16:15:28', '2025-11-12 16:16:19', '00:00:51'),
(54, 22, '2025-11-12 16:16:41', '2025-11-12 16:19:45', '00:03:04'),
(55, 22, '2025-11-12 16:35:31', '2025-11-12 16:38:17', '00:02:46'),
(56, 22, '2025-11-12 16:42:23', '2025-11-12 16:45:54', '00:03:31'),
(58, 22, '2025-11-12 17:07:48', '2025-11-12 17:10:01', '00:02:13'),
(61, 20, '2025-11-12 20:20:57', '2025-11-12 20:31:28', '00:10:31'),
(63, 22, '2025-11-12 21:19:04', '2025-11-12 21:20:47', '00:01:43'),
(64, 22, '2025-11-12 21:21:14', '2025-11-12 21:22:33', '00:01:19'),
(65, 22, '2025-11-12 21:26:29', '2025-11-12 21:28:17', '00:01:48'),
(66, 22, '2025-11-12 21:31:13', '2025-11-12 21:32:37', '00:01:24'),
(68, 22, '2025-11-12 21:50:40', '2025-11-12 21:54:50', '00:04:10'),
(78, 22, '2025-11-12 23:11:34', '2025-11-12 23:13:02', '00:01:28'),
(90, 22, '2025-11-13 00:18:19', '2025-11-13 00:33:29', '00:15:10'),
(98, 22, '2025-11-13 05:35:35', '2025-11-13 05:36:40', '00:01:05'),
(107, 22, '2025-11-13 06:15:07', '2025-11-13 06:15:57', '00:00:50'),
(110, 22, '2025-11-13 06:31:47', '2025-11-13 06:35:28', '00:03:41'),
(113, 20, '2025-11-13 07:00:26', '2025-11-13 07:01:59', '00:01:33'),
(114, 20, '2025-11-13 08:32:44', '2025-11-13 08:33:24', '00:00:40'),
(115, 22, '2025-11-13 08:34:08', '2025-11-13 08:39:30', '00:05:22'),
(116, 22, '2025-11-13 08:50:30', '2025-11-13 08:57:21', '00:06:51'),
(117, 20, '2025-11-13 10:11:18', '2025-11-13 10:13:35', '00:02:17'),
(118, 22, '2025-11-13 10:14:12', '2025-11-13 10:37:09', '00:22:57');

-- --------------------------------------------------------

--
-- Table structure for table `tbl_inventory`
--

CREATE TABLE `tbl_inventory` (
  `ProductID` int(11) NOT NULL,
  `ProductName` varchar(150) NOT NULL,
  `Unit` varchar(50) DEFAULT NULL,
  `UnitPrice` decimal(10,2) DEFAULT 0.00,
  `Stock` int(11) DEFAULT 0
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `tbl_inventory`
--

INSERT INTO `tbl_inventory` (`ProductID`, `ProductName`, `Unit`, `UnitPrice`, `Stock`) VALUES
(1, 'Fabric conditioner / softener', '(1 L)', 130.00, -19),
(2, 'Powder detergent', '(1 kg)', 120.00, 30),
(3, 'Liquid detergent', '(1 L)', 150.00, 10),
(4, 'Bleach', '(1 L)', 90.00, 50),
(5, 'Stain remover', '(250 mL)', 180.00, 12),
(6, 'Laundry sanitizer', '(1 L)', 160.00, 16),
(7, 'Laundry powder', '(25 kg bulk)', 1000.00, 12),
(8, 'Laundry powder sachet', '(65 g)', 40.00, 49);

-- --------------------------------------------------------

--
-- Table structure for table `tbl_inventory_history`
--

CREATE TABLE `tbl_inventory_history` (
  `InventoryID` int(11) NOT NULL,
  `ProductID` int(11) NOT NULL,
  `QuantityChange` int(11) NOT NULL,
  `InventoryStatus` enum('PURCHASE','STOCKIN','STOCKOUT') NOT NULL,
  `StaffID` int(11) DEFAULT NULL,
  `ChangeDate` timestamp NOT NULL DEFAULT current_timestamp()
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `tbl_inventory_history`
--

INSERT INTO `tbl_inventory_history` (`InventoryID`, `ProductID`, `QuantityChange`, `InventoryStatus`, `StaffID`, `ChangeDate`) VALUES
(1, 1, 10, 'STOCKIN', 22, '2025-11-12 02:01:48'),
(2, 1, 5, 'STOCKIN', 22, '2025-11-12 02:02:23'),
(3, 2, 10, 'STOCKIN', 22, '2025-11-12 02:03:15'),
(4, 3, 10, 'STOCKIN', 22, '2025-11-12 02:03:25'),
(5, 4, 100, 'STOCKIN', 22, '2025-11-12 02:03:35'),
(6, 5, 20, 'STOCKIN', 22, '2025-11-12 02:03:45'),
(7, 6, 25, 'STOCKIN', 22, '2025-11-12 02:03:54'),
(8, 7, 15, 'STOCKIN', 22, '2025-11-12 02:04:18'),
(9, 8, 50, 'STOCKIN', 22, '2025-11-12 02:04:28'),
(10, 2, 15, 'STOCKIN', 22, '2025-11-12 02:04:41'),
(11, 4, 50, 'STOCKOUT', 22, '2025-11-12 02:21:51'),
(12, 1, -5, 'STOCKOUT', 21, '2025-11-12 22:25:40'),
(13, 6, -5, 'STOCKOUT', 21, '2025-11-12 22:25:40'),
(14, 8, -1, 'STOCKOUT', 21, '2025-11-12 22:25:40'),
(15, 1, -2, 'STOCKOUT', 21, '2025-11-12 22:35:03'),
(16, 1, -5, 'STOCKOUT', 21, '2025-11-12 22:44:03'),
(17, 1, -3, 'STOCKOUT', 21, '2025-11-12 22:45:30'),
(18, 1, -6, 'STOCKOUT', 21, '2025-11-12 22:50:52'),
(19, 7, -1, 'STOCKOUT', 21, '2025-11-12 22:50:52'),
(20, 1, -1, 'STOCKOUT', 21, '2025-11-12 22:55:14'),
(21, 5, -5, 'STOCKOUT', 21, '2025-11-12 22:55:14'),
(22, 6, -1, 'STOCKOUT', 21, '2025-11-12 22:55:14'),
(23, 1, -6, 'STOCKOUT', 21, '2025-11-13 00:38:34'),
(24, 6, -1, 'STOCKOUT', 21, '2025-11-13 00:38:34'),
(25, 1, -6, 'STOCKOUT', 21, '2025-11-13 00:51:40'),
(26, 6, -1, 'STOCKOUT', 21, '2025-11-13 00:51:40'),
(27, 2, 10, 'STOCKIN', 22, '2025-11-13 02:15:26'),
(28, 2, 5, 'STOCKOUT', 22, '2025-11-13 02:16:34'),
(29, 5, -3, 'STOCKOUT', 21, '2025-11-13 02:27:53'),
(30, 6, -1, 'STOCKOUT', 21, '2025-11-13 02:27:53'),
(31, 7, -2, 'STOCKOUT', 21, '2025-11-13 02:27:53');

-- --------------------------------------------------------

--
-- Table structure for table `tbl_laundry_machine`
--

CREATE TABLE `tbl_laundry_machine` (
  `MachineID` int(11) NOT NULL,
  `MachineName` varchar(100) NOT NULL,
  `MachineType` enum('Washer','Dryer','Washer & Dryer') NOT NULL,
  `Status` enum('Available','In Use','Under Maintenance') DEFAULT 'Available',
  `StartTime` datetime DEFAULT NULL,
  `EndTime` datetime DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `tbl_laundry_machine`
--

INSERT INTO `tbl_laundry_machine` (`MachineID`, `MachineName`, `MachineType`, `Status`, `StartTime`, `EndTime`) VALUES
(1, 'Machine Washer 1', 'Washer', 'Under Maintenance', NULL, NULL),
(2, 'Machine Washer 2', 'Washer', 'In Use', '2025-11-13 08:38:19', '2025-11-13 10:08:19'),
(3, 'Machine Washer 3', 'Washer', 'Available', NULL, NULL),
(4, 'Machine Dryer 1', 'Dryer', 'Available', NULL, NULL),
(5, 'Machine Dryer 2', 'Dryer', 'In Use', NULL, NULL),
(6, 'Machine Dryer 3', 'Dryer', 'Available', NULL, NULL),
(7, 'Machine Washer & Dryer 1', 'Washer & Dryer', 'In Use', '2025-11-13 10:27:25', '2025-11-13 12:27:25'),
(8, 'Machine Washer & Dryer 2', 'Washer & Dryer', 'In Use', '2025-11-13 08:51:35', '2025-11-13 10:21:35'),
(9, 'Machine Washer & Dryer 3', 'Washer & Dryer', 'Available', NULL, NULL);

-- --------------------------------------------------------

--
-- Table structure for table `tbl_orders`
--

CREATE TABLE `tbl_orders` (
  `OrderID` int(11) NOT NULL,
  `Transaction_ID` int(11) NOT NULL,
  `StaffID` int(11) DEFAULT NULL,
  `OrderDate` timestamp NOT NULL DEFAULT current_timestamp(),
  `TotalAmount` decimal(12,2) DEFAULT 0.00,
  `MachineID` int(11) DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `tbl_orders`
--

INSERT INTO `tbl_orders` (`OrderID`, `Transaction_ID`, `StaffID`, `OrderDate`, `TotalAmount`, `MachineID`) VALUES
(2896, 7, 21, '2025-11-12 15:51:42', 216.67, 1),
(5335, 6, 21, '2025-11-12 15:49:27', 110.00, 5),
(5336, 10, 21, '2025-11-12 16:04:54', 216.67, 2),
(5337, 11, 21, '2025-11-12 16:18:47', 110.00, 3),
(5338, 12, 21, '2025-11-12 22:25:40', 1530.00, 4),
(5339, 13, 21, '2025-11-12 22:35:03', 350.00, 1),
(5340, 14, 21, '2025-11-12 22:44:03', 730.00, 2),
(5341, 15, 21, '2025-11-12 22:45:30', 450.00, 5),
(5342, 16, 21, '2025-11-12 22:50:52', 1830.00, 6),
(5343, 17, 21, '2025-11-12 22:55:14', 1270.00, 4),
(5344, 18, 21, '2025-11-13 00:38:34', 990.00, 2),
(5345, 19, 21, '2025-11-13 00:51:40', 1040.00, 8),
(5346, 20, 21, '2025-11-13 02:27:53', 2890.00, 7);

-- --------------------------------------------------------

--
-- Table structure for table `tbl_order_product`
--

CREATE TABLE `tbl_order_product` (
  `OrderProductID` int(11) NOT NULL,
  `OrderID` int(11) NOT NULL,
  `ProductID` int(11) NOT NULL,
  `Quantity` int(11) NOT NULL DEFAULT 1
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `tbl_order_product`
--

INSERT INTO `tbl_order_product` (`OrderProductID`, `OrderID`, `ProductID`, `Quantity`) VALUES
(1, 5338, 1, 5),
(2, 5338, 6, 5),
(3, 5338, 8, 1),
(4, 5339, 1, 2),
(5, 5340, 1, 5),
(6, 5341, 1, 3),
(7, 5342, 1, 6),
(8, 5342, 7, 1),
(9, 5343, 1, 1),
(10, 5343, 5, 5),
(11, 5343, 6, 1),
(12, 5344, 1, 6),
(13, 5344, 6, 1),
(14, 5345, 1, 6),
(15, 5345, 6, 1),
(16, 5346, 5, 3),
(17, 5346, 6, 1),
(18, 5346, 7, 2);

-- --------------------------------------------------------

--
-- Table structure for table `tbl_order_service`
--

CREATE TABLE `tbl_order_service` (
  `OrderServiceID` int(11) NOT NULL,
  `OrderID` int(11) NOT NULL,
  `LoadWeight` int(11) DEFAULT 1,
  `ServiceType` enum('WASH','DRY','WASH & DRY') DEFAULT NULL,
  `BasePrice` decimal(10,2) DEFAULT NULL,
  `EstimatedTime` timestamp NULL DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `tbl_order_service`
--

INSERT INTO `tbl_order_service` (`OrderServiceID`, `OrderID`, `LoadWeight`, `ServiceType`, `BasePrice`, `EstimatedTime`) VALUES
(57952, 2896, 10, 'WASH', 216.67, '2025-11-12 17:51:37'),
(70555, 5335, 5, 'DRY', 110.00, '2025-11-12 17:49:22'),
(70556, 5336, 10, 'WASH', 216.67, '2025-11-12 18:04:51'),
(70557, 5337, 5, 'WASH', 110.00, '2025-11-12 17:48:42'),
(70558, 5338, 5, 'DRY', 90.00, '2025-11-12 23:55:37'),
(70559, 5339, 6, 'WASH', 110.00, '2025-11-13 00:04:57'),
(70560, 5340, 6, 'WASH', 130.00, '2025-11-13 00:43:55'),
(70561, 5341, 7, 'DRY', 90.00, '2025-11-13 00:15:23'),
(70562, 5342, 4, 'DRY', 110.00, '2025-11-13 00:50:49'),
(70563, 5343, 2, 'DRY', 90.00, '2025-11-13 00:25:10'),
(70564, 5344, 1, 'WASH', 110.00, '2025-11-13 02:08:19'),
(70565, 5345, 4, 'WASH & DRY', 160.00, '2025-11-13 02:21:35'),
(70566, 5346, 5, 'WASH & DRY', 190.00, '2025-11-13 04:27:25');

-- --------------------------------------------------------

--
-- Table structure for table `tbl_staff_info`
--

CREATE TABLE `tbl_staff_info` (
  `StaffID` int(11) NOT NULL,
  `UserInfoID` int(11) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `tbl_staff_info`
--

INSERT INTO `tbl_staff_info` (`StaffID`, `UserInfoID`) VALUES
(21, 22),
(22, 23),
(23, 24),
(24, 25);

-- --------------------------------------------------------

--
-- Table structure for table `tbl_transaction`
--

CREATE TABLE `tbl_transaction` (
  `TransactionID` int(11) NOT NULL,
  `StaffID` int(11) DEFAULT NULL,
  `TransactionDate` timestamp NOT NULL DEFAULT current_timestamp(),
  `AmountPaid` decimal(12,2) NOT NULL DEFAULT 0.00,
  `PaymentMethod` enum('CASH','GCASH','CARD','ONLINE') DEFAULT 'CASH',
  `AmountChange` int(20) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `tbl_transaction`
--

INSERT INTO `tbl_transaction` (`TransactionID`, `StaffID`, `TransactionDate`, `AmountPaid`, `PaymentMethod`, `AmountChange`) VALUES
(6, 21, '2025-11-12 15:49:27', 1500.00, 'CASH', 230),
(7, 21, '2025-11-12 15:51:42', 2000.00, 'CASH', 463),
(10, 21, '2025-11-12 16:04:54', 3000.00, 'CASH', 483),
(11, 21, '2025-11-12 16:18:47', 3000.00, 'CASH', 490),
(12, 21, '2025-11-12 22:25:40', 2000.00, 'CASH', 470),
(13, 21, '2025-11-12 22:35:03', 500.00, 'CASH', 150),
(14, 21, '2025-11-12 22:44:03', 1000.00, 'CASH', 270),
(15, 21, '2025-11-12 22:45:30', 500.00, 'CASH', 50),
(16, 21, '2025-11-12 22:50:52', 2000.00, 'GCASH', 170),
(17, 21, '2025-11-12 22:55:14', 1500.00, 'CASH', 230),
(18, 21, '2025-11-13 00:38:34', 1000.00, 'CARD', 10),
(19, 21, '2025-11-13 00:51:40', 1200.00, 'GCASH', 160),
(20, 21, '2025-11-13 02:27:53', 3000.00, 'CASH', 110);

-- --------------------------------------------------------

--
-- Table structure for table `tbl_user_auth`
--

CREATE TABLE `tbl_user_auth` (
  `UserAuthID` int(11) NOT NULL,
  `UserInfoID` int(11) NOT NULL,
  `Username` varchar(100) NOT NULL,
  `PasswordHash` varchar(255) NOT NULL,
  `Role` enum('OWNER','STAFF') NOT NULL DEFAULT 'STAFF',
  `AccStatus` enum('ACTIVE','INACTIVE') NOT NULL DEFAULT 'ACTIVE'
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `tbl_user_auth`
--

INSERT INTO `tbl_user_auth` (`UserAuthID`, `UserInfoID`, `Username`, `PasswordHash`, `Role`, `AccStatus`) VALUES
(18, 20, 'The GA', '8f1352f06536af248431255744737fa971a8c00553d26c1abb758e193c8fc04f', 'OWNER', 'ACTIVE'),
(20, 22, 'The D', '57ddeab3730d66a45fad6b81d1867ceb3f82b2090415b743309e84625759a0d8', 'STAFF', 'ACTIVE'),
(21, 23, 'J Poor', '5999b40484b566605eb639199a656a33c7d1d45cd2c30fddcd0723aa6953c15d', 'STAFF', 'ACTIVE'),
(22, 24, 'alexa', 'c98aac991c520b6ede275c4a0a6da21038f93e7ac6c0537c58afd1a2e1ca307b', 'STAFF', 'INACTIVE'),
(23, 25, 'biancakes', '946b6e1dbe43f5f43ad90b590ae6b7649d3a1e9789d07ab0e0c242af3182193d', 'STAFF', 'ACTIVE');

-- --------------------------------------------------------

--
-- Table structure for table `tbl_user_info`
--

CREATE TABLE `tbl_user_info` (
  `UserInfoID` int(11) NOT NULL,
  `FullName` varchar(150) NOT NULL,
  `ContactNumber` varchar(30) DEFAULT NULL,
  `Email` varchar(150) DEFAULT NULL,
  `Address` varchar(255) DEFAULT NULL,
  `CreatedAt` timestamp NOT NULL DEFAULT current_timestamp()
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `tbl_user_info`
--

INSERT INTO `tbl_user_info` (`UserInfoID`, `FullName`, `ContactNumber`, `Email`, `Address`, `CreatedAt`) VALUES
(20, 'The GA', '09123456789', 'jayarcanilao@gmail.com', 'jaifj', '2025-11-06 15:58:00'),
(22, 'The D', '09123456781', 'crisjonrich@gmail.com', 'San Pedro', '2025-11-06 16:12:34'),
(23, 'J Poor', '09123456789', 'jonpoorcanilao@gmail.com', 'TF', '2025-11-10 13:21:21'),
(24, 'alexa masarap', '09123456789', 'ronanjustinega44@gmail.com', '1233', '2025-11-10 13:43:07'),
(25, 'biancakes', '09123456789', 'adieclav02@gmail.com', 'San Pedro', '2025-11-10 14:16:52');

--
-- Indexes for dumped tables
--

--
-- Indexes for table `tbl_account_creation_logs`
--
ALTER TABLE `tbl_account_creation_logs`
  ADD PRIMARY KEY (`CreationLogID`),
  ADD KEY `CreatorID` (`CreatorID`),
  ADD KEY `CreateeID` (`CreateeID`);

--
-- Indexes for table `tbl_attendance`
--
ALTER TABLE `tbl_attendance`
  ADD PRIMARY KEY (`AttendanceID`),
  ADD KEY `StaffID` (`UserInfoID`);

--
-- Indexes for table `tbl_inventory`
--
ALTER TABLE `tbl_inventory`
  ADD PRIMARY KEY (`ProductID`);

--
-- Indexes for table `tbl_inventory_history`
--
ALTER TABLE `tbl_inventory_history`
  ADD PRIMARY KEY (`InventoryID`),
  ADD KEY `ProductID` (`ProductID`),
  ADD KEY `fk_inventory_history_staff` (`StaffID`);

--
-- Indexes for table `tbl_laundry_machine`
--
ALTER TABLE `tbl_laundry_machine`
  ADD PRIMARY KEY (`MachineID`);

--
-- Indexes for table `tbl_orders`
--
ALTER TABLE `tbl_orders`
  ADD PRIMARY KEY (`OrderID`),
  ADD KEY `StaffID` (`StaffID`),
  ADD KEY `Transaction_ID` (`Transaction_ID`),
  ADD KEY `fk_orders_machine` (`MachineID`);

--
-- Indexes for table `tbl_order_product`
--
ALTER TABLE `tbl_order_product`
  ADD PRIMARY KEY (`OrderProductID`),
  ADD KEY `ProductID` (`ProductID`),
  ADD KEY `idx_order_product_order` (`OrderID`);

--
-- Indexes for table `tbl_order_service`
--
ALTER TABLE `tbl_order_service`
  ADD PRIMARY KEY (`OrderServiceID`),
  ADD KEY `tbl_order_service_ibfk_1` (`OrderID`),
  ADD KEY `tbl_order_service_ibfk_2` (`ServiceType`);

--
-- Indexes for table `tbl_staff_info`
--
ALTER TABLE `tbl_staff_info`
  ADD PRIMARY KEY (`StaffID`),
  ADD KEY `fk_staff_userinfo` (`UserInfoID`);

--
-- Indexes for table `tbl_transaction`
--
ALTER TABLE `tbl_transaction`
  ADD PRIMARY KEY (`TransactionID`),
  ADD KEY `StaffID` (`StaffID`);

--
-- Indexes for table `tbl_user_auth`
--
ALTER TABLE `tbl_user_auth`
  ADD PRIMARY KEY (`UserAuthID`),
  ADD UNIQUE KEY `Username` (`Username`),
  ADD KEY `UserInfoID` (`UserInfoID`);

--
-- Indexes for table `tbl_user_info`
--
ALTER TABLE `tbl_user_info`
  ADD PRIMARY KEY (`UserInfoID`);

--
-- AUTO_INCREMENT for dumped tables
--

--
-- AUTO_INCREMENT for table `tbl_account_creation_logs`
--
ALTER TABLE `tbl_account_creation_logs`
  MODIFY `CreationLogID` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=9;

--
-- AUTO_INCREMENT for table `tbl_attendance`
--
ALTER TABLE `tbl_attendance`
  MODIFY `AttendanceID` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=119;

--
-- AUTO_INCREMENT for table `tbl_inventory`
--
ALTER TABLE `tbl_inventory`
  MODIFY `ProductID` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=9;

--
-- AUTO_INCREMENT for table `tbl_inventory_history`
--
ALTER TABLE `tbl_inventory_history`
  MODIFY `InventoryID` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=32;

--
-- AUTO_INCREMENT for table `tbl_laundry_machine`
--
ALTER TABLE `tbl_laundry_machine`
  MODIFY `MachineID` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=11;

--
-- AUTO_INCREMENT for table `tbl_orders`
--
ALTER TABLE `tbl_orders`
  MODIFY `OrderID` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=5347;

--
-- AUTO_INCREMENT for table `tbl_order_product`
--
ALTER TABLE `tbl_order_product`
  MODIFY `OrderProductID` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=19;

--
-- AUTO_INCREMENT for table `tbl_order_service`
--
ALTER TABLE `tbl_order_service`
  MODIFY `OrderServiceID` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=70567;

--
-- AUTO_INCREMENT for table `tbl_staff_info`
--
ALTER TABLE `tbl_staff_info`
  MODIFY `StaffID` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=25;

--
-- AUTO_INCREMENT for table `tbl_transaction`
--
ALTER TABLE `tbl_transaction`
  MODIFY `TransactionID` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=21;

--
-- AUTO_INCREMENT for table `tbl_user_auth`
--
ALTER TABLE `tbl_user_auth`
  MODIFY `UserAuthID` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=24;

--
-- AUTO_INCREMENT for table `tbl_user_info`
--
ALTER TABLE `tbl_user_info`
  MODIFY `UserInfoID` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=26;

--
-- Constraints for dumped tables
--

--
-- Constraints for table `tbl_account_creation_logs`
--
ALTER TABLE `tbl_account_creation_logs`
  ADD CONSTRAINT `tbl_account_creation_logs_ibfk_1` FOREIGN KEY (`CreatorID`) REFERENCES `tbl_user_info` (`UserInfoID`),
  ADD CONSTRAINT `tbl_account_creation_logs_ibfk_2` FOREIGN KEY (`CreateeID`) REFERENCES `tbl_user_info` (`UserInfoID`);

--
-- Constraints for table `tbl_attendance`
--
ALTER TABLE `tbl_attendance`
  ADD CONSTRAINT `fk_userinfo_attendance` FOREIGN KEY (`UserInfoID`) REFERENCES `tbl_user_info` (`UserInfoID`) ON DELETE CASCADE ON UPDATE CASCADE;

--
-- Constraints for table `tbl_inventory_history`
--
ALTER TABLE `tbl_inventory_history`
  ADD CONSTRAINT `fk_inventory_history_staff` FOREIGN KEY (`StaffID`) REFERENCES `tbl_staff_info` (`StaffID`),
  ADD CONSTRAINT `tbl_inventory_history_ibfk_1` FOREIGN KEY (`ProductID`) REFERENCES `tbl_inventory` (`ProductID`) ON DELETE CASCADE ON UPDATE CASCADE;

--
-- Constraints for table `tbl_orders`
--
ALTER TABLE `tbl_orders`
  ADD CONSTRAINT `fk_orders_machine` FOREIGN KEY (`MachineID`) REFERENCES `tbl_laundry_machine` (`MachineID`) ON DELETE SET NULL ON UPDATE CASCADE,
  ADD CONSTRAINT `tbl_orders_ibfk_2` FOREIGN KEY (`StaffID`) REFERENCES `tbl_staff_info` (`StaffID`) ON DELETE SET NULL ON UPDATE CASCADE,
  ADD CONSTRAINT `tbl_orders_ibfk_3` FOREIGN KEY (`Transaction_ID`) REFERENCES `tbl_transaction` (`TransactionID`) ON DELETE CASCADE ON UPDATE CASCADE;

--
-- Constraints for table `tbl_order_product`
--
ALTER TABLE `tbl_order_product`
  ADD CONSTRAINT `tbl_order_product_ibfk_1` FOREIGN KEY (`OrderID`) REFERENCES `tbl_orders` (`OrderID`) ON DELETE CASCADE ON UPDATE CASCADE,
  ADD CONSTRAINT `tbl_order_product_ibfk_2` FOREIGN KEY (`ProductID`) REFERENCES `tbl_inventory` (`ProductID`) ON UPDATE CASCADE;

--
-- Constraints for table `tbl_order_service`
--
ALTER TABLE `tbl_order_service`
  ADD CONSTRAINT `tbl_order_service_ibfk_1` FOREIGN KEY (`OrderID`) REFERENCES `tbl_orders` (`OrderID`) ON DELETE CASCADE ON UPDATE CASCADE;

--
-- Constraints for table `tbl_staff_info`
--
ALTER TABLE `tbl_staff_info`
  ADD CONSTRAINT `fk_staff_userinfo` FOREIGN KEY (`UserInfoID`) REFERENCES `tbl_user_info` (`UserInfoID`) ON DELETE CASCADE ON UPDATE CASCADE;

--
-- Constraints for table `tbl_transaction`
--
ALTER TABLE `tbl_transaction`
  ADD CONSTRAINT `tbl_transaction_ibfk_2` FOREIGN KEY (`StaffID`) REFERENCES `tbl_staff_info` (`StaffID`) ON DELETE SET NULL ON UPDATE CASCADE;

--
-- Constraints for table `tbl_user_auth`
--
ALTER TABLE `tbl_user_auth`
  ADD CONSTRAINT `tbl_user_auth_ibfk_1` FOREIGN KEY (`UserInfoID`) REFERENCES `tbl_user_info` (`UserInfoID`) ON DELETE CASCADE ON UPDATE CASCADE;
COMMIT;

/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
