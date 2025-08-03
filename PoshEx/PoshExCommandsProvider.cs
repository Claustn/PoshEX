// Copyright (c) Microsoft Corporation
// The Microsoft Corporation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using Microsoft.CommandPalette.Extensions;
using Microsoft.CommandPalette.Extensions.Toolkit;
using System.Management.Automation;
using System.IO;

namespace PoshEx;

public partial class PoshExCommandsProvider : CommandProvider
{
    private readonly ICommandItem[] _commands;

    public PoshExCommandsProvider()
    {
        DisplayName = "Posh Executor";
        Icon = IconHelpers.FromRelativePath("Assets\\StoreLogo.png");
        _commands = [
            new CommandItem(new PoshExPage()) { Title = DisplayName },
            new CommandItem(
                title: " CTN Test 1",
                action: () => { System.Diagnostics.Process.Start("pwsh.exe", "-File c:\\source\\test.ps1"); })
            {
                    Icon = new IconInfo("C:\\Program Files\\PowerShell\\7\\pwsh.exe"),
                },

            new CommandItem(
                title: "CTN PowerShell3",
                action: () => {
                    PowerShell ps = PowerShell.Create();
                    ps.AddScript(File.ReadAllText(@"c:\\source\\test.ps1")).Invoke(); })
                {
                    Icon = new IconInfo("C:\\Program Files\\PowerShell\\7\\pwsh.exe"),
                },


        ];
    }
    public override ICommandItem[] TopLevelCommands()
    {
        return _commands;
    }

}
