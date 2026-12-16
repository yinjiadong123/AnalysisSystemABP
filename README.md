# AnalysisSystemABP

测风激光雷达分析平台，包含 .NET 8 后端、Avalonia 客户端和数据库迁移工具。部署说明见 [deployment.md](deployment.md)。

本仓库只包含源码、示例配置与文档。部署前请在本地配置实际的 `ConnectionStrings`，不要提交账号密码或现场配置。构建对应项目或运行算法测试前，请从获授权的渠道取得所需原生库并放入 `AlgorithmEx/dll/`。Linux 后端需要 `WindL2.so` 和 `libWindAerosolAnalysis.so`，Windows 对应项目按项目文件提供所需 DLL。部署包、采集数据和原生库不随本仓库分发。
